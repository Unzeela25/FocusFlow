using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace FocusFlow
{
    internal interface ITaskStatusStrategy
    {
        void ApplyStatus(TaskItem task, GridViewRow row);
    }

    public class CompletedStatusStrategy : ITaskStatusStrategy
    {
        public void ApplyStatus(TaskItem task, GridViewRow row)
        {
            row.BackColor = System.Drawing.Color.Green;
            UpdateAnalytics(task.UserId);
        }

        private void UpdateAnalytics(int userId)
        {
            string connString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = @"UPDATE Analytics 
                                SET CompletedTasks = CompletedTasks + 1,
                                    LastUpdated = GETDATE()
                                WHERE UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    public class PendingStatusStrategy : ITaskStatusStrategy
    {
        public void ApplyStatus(TaskItem task, GridViewRow row)
        {
            row.BackColor = System.Drawing.Color.Red;
        }
    }

    public class OngoingStatusStrategy : ITaskStatusStrategy
    {
        public void ApplyStatus(TaskItem task, GridViewRow row)
        {
            row.BackColor = System.Drawing.Color.Orange;
        }
    }
}

