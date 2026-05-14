using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


namespace FocusFlow
{
    public partial class Main : System.Web.UI.Page
    {
        private int selectedTaskId = -1;
        public List<TaskItem> taskList
        {
            get
            {
                var userId = Session["UserId"];
                if (userId == null)
                    return new List<TaskItem>();

                if (Session["AllUserTasks"] == null)
                {
                    Session["AllUserTasks"] = new Dictionary<int, List<TaskItem>>();
                }

                var taskDict = (Dictionary<int, List<TaskItem>>)Session["AllUserTasks"];

                if (!taskDict.ContainsKey((int)userId))
                {
                    taskDict[(int)userId] = new List<TaskItem>();
                }

                return taskDict[(int)userId];
            }
            set
            {
                var userId = Session["UserId"];
                if (userId == null) return;

                if (Session["AllUserTasks"] == null)
                {
                    Session["AllUserTasks"] = new Dictionary<int, List<TaskItem>>();
                }

                var taskDict = (Dictionary<int, List<TaskItem>>)Session["AllUserTasks"];
                taskDict[(int)userId] = value;
            }

        }

        static int selectedIndex = -1;
        private static ThemeContext themeContext = new ThemeContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["ThemeCss"] = themeContext.GetCssClass();
                if (Session["AllUserTasks"] == null ||
          !((Dictionary<int, List<TaskItem>>)Session["AllUserTasks"]).ContainsKey((int)Session["UserId"]))
                {
                    LoadTasksFromDatabase();
                }
                BindGrid();
            }

            var tm = TimerManager.Instance;
            if (tm.IsRunning)
            {
                int mins = tm.RemainingSeconds / 60;
                int secs = tm.RemainingSeconds % 60;
                lblTimerCountdown.Text = $"Time remaining: {mins:D2}:{secs:D2}";
            }
            else
            {
                lblTimerCountdown.Text = "";
            }

            string themeClass = Session["ThemeCss"] as string ?? "light-theme";
            bodyTag.Attributes["class"] = themeClass;

        }
        private void BindGrid()
        {
            gvTasks.DataSource = taskList;
            gvTasks.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string taskText = txtTask.Text.Trim();
            string selectedCategory = ddlCategory.SelectedValue;
            string selectedStatus = ddlStatus.SelectedValue;

            if (string.IsNullOrWhiteSpace(taskText))
            {
                lblTimerMessage.Text = "Task name cannot be empty.";
                return;
            }

            if (string.IsNullOrWhiteSpace(selectedCategory))
            {
                lblTimerMessage.Text = "Please select a category.";
                return;
            }

            // Create task using your factory
            Task_factory newTask = TaskFactory.CreateTask(selectedCategory, taskText);

            // Add new TaskItem with the Status coming from the dropdown
            taskList.Add(new TaskItem
            {
                Category = newTask.Category,
                Task = newTask.Name,
                Status = selectedStatus
            });

            // Save task in database linked to current user
            AddTask(newTask.Name, newTask.Category, selectedStatus);

            // Clear inputs after adding
            txtTask.Text = "";
            ddlCategory.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;

            BindGrid();
        }
        
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedIndex >= 0 && selectedIndex < taskList.Count && !string.IsNullOrWhiteSpace(txtTask.Text))
            {
                // Get the new values
                string updatedTask = txtTask.Text.Trim();
                string updatedCategory = ddlCategory.SelectedValue;
                string updatedStatus = ddlStatus.SelectedValue;

                // Update in memory
                taskList[selectedIndex].Task = updatedTask;
                taskList[selectedIndex].Category = updatedCategory;
                taskList[selectedIndex].Status = updatedStatus;

                // Update in database
                UpdateTaskInDatabase(selectedTaskId, updatedTask, updatedCategory, updatedStatus);

                // If status changed to Completed, update analytics
                if (updatedStatus == "Completed")
                {
                    UpdateAnalyticsCompletedTasks((int)Session["UserId"]);
                }

                // Reset UI
                txtTask.Text = "";
                ddlCategory.SelectedIndex = 0;
                ddlStatus.SelectedIndex = 0;
                selectedIndex = -1;
                selectedTaskId = -1;

                BindGrid();
            }
        }
        private void UpdateTaskInDatabase(int taskId, string taskName, string category, string status)
        {
            string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = @"UPDATE Tasks 
                        SET TaskName = @TaskName, 
                            Category = @Category, 
                            Status = @Status 
                        WHERE TaskId = @TaskId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TaskName", taskName);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@TaskId", taskId);

                    cmd.ExecuteNonQuery();
                }
            }
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedIndex >= 0 && selectedIndex < taskList.Count)
            {
                taskList.RemoveAt(selectedIndex);
                txtTask.Text = "";
                selectedIndex = -1;
                BindGrid();
            }
        }
        protected void gvTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedIndex = gvTasks.SelectedIndex;
            if (selectedIndex >= 0 && selectedIndex < taskList.Count)
            {
                // Store the selected TaskId
                selectedTaskId = taskList[selectedIndex].TaskId;

                txtTask.Text = taskList[selectedIndex].Task;

                var category = taskList[selectedIndex].Category;
                var ddlItem = ddlCategory.Items.FindByValue(category);
                if (ddlItem != null)
                {
                    ddlCategory.ClearSelection();
                    ddlItem.Selected = true;
                }

                string status = taskList[selectedIndex].Status;
                var statusItem = ddlStatus.Items.FindByValue(status);
                if (statusItem != null)
                {
                    ddlStatus.ClearSelection();
                    statusItem.Selected = true;
                }

            }

        }
        private void UpdateAnalyticsCompletedTasks(int userId)
        {
            string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // Check if analytics record exists
                string checkQuery = "SELECT COUNT(*) FROM Analytics WHERE UserId = @UserId";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserId", userId);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        // Insert new record
                        string insertQuery = @"INSERT INTO Analytics 
                    (UserId, CompletedTasks, LastUpdated)
                    VALUES (@UserId, 1, GETDATE())";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@UserId", userId);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Update existing record
                        string updateQuery = @"UPDATE Analytics 
                    SET CompletedTasks = CompletedTasks + 1,
                        LastUpdated = GETDATE()
                    WHERE UserId = @UserId";
                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@UserId", userId);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }


        private void LoadTasksFromDatabase()
        {
       
            int userId = (int)Session["UserId"];
            List<TaskItem> loadedTasks = new List<TaskItem>();

            string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT TaskId, TaskName, Category, Status FROM Tasks WHERE UserId = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            loadedTasks.Add(new TaskItem
                            {
                                TaskId = Convert.ToInt32(reader["TaskId"]),
                                Task = reader["TaskName"].ToString(),
                                Category = reader["Category"].ToString(),
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }

            taskList = loadedTasks;
        }

        protected void btnStartTimer_Click(object sender, EventArgs e)
        {
            lblTimerMessage.Text = "";

            if (gvTasks.SelectedIndex == -1)
            {
                lblTimerMessage.Text = "Please select a task first.";
                return;
            }

            if (!int.TryParse(txtTimerMinutes.Text, out int minutes) || minutes < 1 || minutes > 45)
            {
                lblTimerMessage.Text = "Enter 1–45 minutes.";
                return;
            }

            string selectedCategory = ddlCategory.SelectedValue;
            if (string.IsNullOrEmpty(selectedCategory))
            {
                lblTimerMessage.Text = "Please select a category.";
                return;
            }

            var tm = TimerManager.Instance;
            if (!tm.IsRunning)
            {
                int totalSeconds = minutes * 60;
                tm.Start(totalSeconds, TimerTick);
                hfRemainingSeconds.Value = totalSeconds.ToString();

                string script = $"startClientTimer({totalSeconds});";
                ClientScript.RegisterStartupScript(this.GetType(), "StartTimerScript", script, true);

                lblTimerCountdown.Text = $"Timer started for {minutes} minute(s).";

                InsertTimerForTask(taskList[gvTasks.SelectedIndex].Task, minutes);
            }
            else
            {
                lblTimerMessage.Text = "A timer is already running.";
            }
        }
        private void InsertTimerForTask(string taskName, int durationMin)
        {
            int userId = (int)Session["UserId"];
            string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // Get the TaskId for this task and user
                string getTaskIdQuery = "SELECT TaskId FROM Tasks WHERE TaskName = @TaskName AND UserId = @UserId";
                SqlCommand getTaskIdCmd = new SqlCommand(getTaskIdQuery, conn);
                getTaskIdCmd.Parameters.AddWithValue("@TaskName", taskName);
                getTaskIdCmd.Parameters.AddWithValue("@UserId", userId);

                object result = getTaskIdCmd.ExecuteScalar();
                if (result == null) return;

                int taskId = (int)result;

                // Insert into Timers table
                string insertTimerQuery = @"INSERT INTO Timers (TaskId, StartTime, DurationMin, IsActive) 
                                    VALUES (@TaskId, @StartTime, @DurationMin, @IsActive)";

                SqlCommand insertCmd = new SqlCommand(insertTimerQuery, conn);
                insertCmd.Parameters.AddWithValue("@TaskId", taskId);
                insertCmd.Parameters.AddWithValue("@StartTime", DateTime.Now);
                insertCmd.Parameters.AddWithValue("@DurationMin", durationMin);
                insertCmd.Parameters.AddWithValue("@IsActive", true);

                insertCmd.ExecuteNonQuery();
                UpdateAnalytics(userId, durationMin);
            }
        }
        void UpdateAnalytics(int userId, int durationMinutes)
        {
            string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // Check if analytics row exists
                string checkQuery = "SELECT COUNT(*) FROM Analytics WHERE UserId = @UserId";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserId", userId);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        // Insert new row
                        string insertQuery = @"INSERT INTO Analytics (UserId, FocusMinutes, TotalTasks, CompletedTasks, LastUpdated)
                                       VALUES (@UserId, @Minutes, 1, 0, GETDATE())";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@UserId", userId);
                            insertCmd.Parameters.AddWithValue("@Minutes", durationMinutes);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Update existing row
                        string updateQuery = @"UPDATE Analytics 
                                       SET FocusMinutes = FocusMinutes + @Minutes,
                                           TotalTasks = TotalTasks + 1,
                                           LastUpdated = GETDATE()
                                       WHERE UserId = @UserId";
                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@UserId", userId);
                            updateCmd.Parameters.AddWithValue("@Minutes", durationMinutes);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void TimerTick(object state)
        {
            TimerManager.Instance.Tick();
        }
        protected void btnCancelTimer_Click(object sender, EventArgs e)
        {
            TimerManager.Instance.Stop();
            string script = $"stopClientTimer();";
            ClientScript.RegisterStartupScript(this.GetType(), "StopTimerScript", script, true);
            lblTimerMessage.Text = "Timer canceled.";
            lblTimerCountdown.Text = "";
        }

        protected void btnToggleTheme_Click(object sender, EventArgs e)
        {
            themeContext.Toggle();
            Session["ThemeCss"] = themeContext.GetCssClass();
            Response.Redirect(Request.RawUrl); // reload to apply theme
        }
        private void UpdateTaskStatus(int taskId, string status)
        {
            string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                string query = "UPDATE Tasks SET Status = @Status WHERE TaskId = @TaskId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@TaskId", taskId);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        protected void GridViewTasks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "MarkCompleted")
            {
                int taskId = Convert.ToInt32(e.CommandArgument);

                // 1. Update the task status first
                UpdateTaskStatus(taskId, "Completed");

                // 2. Now update analytics after task status is changed
                UpdateAnalyticsCompletedTasks((int)Session["UserId"]);

                // 3. Reload the GridView
                BindGrid();
            }
        }

        protected void gvTasks_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TaskItem task = (TaskItem)e.Row.DataItem;
                task.ApplyStatus(e.Row);

                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvTasks, "Select$" + e.Row.RowIndex);
                e.Row.Style.Add("cursor", "pointer");
            }
        }
        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;

            GridViewRow row = ddl.NamingContainer as GridViewRow;

            if (row != null)
            {
                int taskId = Convert.ToInt32(gvTasks.DataKeys[row.RowIndex].Value);
                string newStatus = ddl.SelectedValue;

                UpdateTaskStatus(taskId, newStatus);

                if (newStatus == "Completed")
                    UpdateAnalyticsCompletedTasks((int)Session["UserId"]);

                BindGrid(); // Refresh the grid
            }
        }

        private void AddTask(string taskName, string category, string status)
        {

            int userId = (int)Session["UserId"];
            string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "INSERT INTO Tasks (UserId, TaskName, Category, Status) VALUES (@UserId, @TaskName, @Category, @Status)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@TaskName", taskName);
                cmd.Parameters.AddWithValue("@Category", category);
                cmd.Parameters.AddWithValue("@Status", status);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

    }
}


