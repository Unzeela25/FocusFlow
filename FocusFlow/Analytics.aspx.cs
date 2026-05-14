using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FocusFlow
{
    public partial class Analytics : System.Web.UI.Page
    {
        protected string DailyLabelsJson;
        protected string DailyTimesJson;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int currentUserId = Convert.ToInt32(Session["UserId"]); // Ensure UserId is set in session

                Dictionary<string, int> dailyMinutes = new Dictionary<string, int>
        {
            { "Mon", 0 }, { "Tue", 0 }, { "Wed", 0 },
            { "Thu", 0 }, { "Fri", 0 }, { "Sat", 0 }, { "Sun", 0 }
        };

                int totalTasks = 0;

                string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
                string query = @"
            SELECT DATENAME(WEEKDAY, t.StartTime) AS DayName, 
                   SUM(t.DurationMin) AS TotalMinutes, 
                   COUNT(*) AS TaskCount
            FROM Timers t
            INNER JOIN Tasks ts ON t.TaskId = ts.TaskId
            WHERE ts.UserId = @UserId
              AND t.StartTime >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
              AND t.StartTime <= GETDATE()
            GROUP BY DATENAME(WEEKDAY, t.StartTime)
        ";

                using (SqlConnection conn = new SqlConnection(connString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", currentUserId);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string day = reader.GetString(0).Substring(0, 3); // "Monday" -> "Mon"
                            int minutes = reader.GetInt32(1);
                            int taskCount = reader.GetInt32(2);

                            if (dailyMinutes.ContainsKey(day))
                                dailyMinutes[day] = minutes;

                            totalTasks += taskCount;
                        }
                    }
                }

                string[] dayOrder = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
                List<string> labels = new List<string>();
                List<int> values = new List<int>();
                int totalMinutes = 0;

                foreach (string day in dayOrder)
                {
                    labels.Add(day);
                    values.Add(dailyMinutes[day]);
                    totalMinutes += dailyMinutes[day];
                }

                JavaScriptSerializer js = new JavaScriptSerializer();
                DailyLabelsJson = js.Serialize(labels);
                DailyTimesJson = js.Serialize(values);

                lblTotalTime.Text = $"Total Time Spent This Week: <b>{totalMinutes} minutes</b>";
                lblTotalTasks.Text = $"Total Tasks Tracked This Week: <b>{totalTasks}</b>";
            }
        }
        protected void btnLogout_click(object sender, EventArgs e)
        {
            Session.Clear(); // Clear session data
            Response.Redirect("Login.aspx"); // Redirect to login page
        }


    }
}