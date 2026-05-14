using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using System.Web.UI.WebControls;

namespace FocusFlow
{
    public class TaskItem
    {

        public int TaskId { get; set; }
        public string Category { get; set; }
        public string Task { get; set; }
        public string Status { get; set; }

        public int UserId { get; set; }
        // Dictionary to map status string to strategy
        private static readonly Dictionary<string, ITaskStatusStrategy> _strategies =
            new Dictionary<string, ITaskStatusStrategy>(StringComparer.OrdinalIgnoreCase)
            {
                ["Completed"] = new CompletedStatusStrategy(),
                ["Pending"] = new PendingStatusStrategy(),
                ["Ongoing"] = new OngoingStatusStrategy()
            };

        // Method to apply the correct status strategy
        public void ApplyStatus(GridViewRow row)
        {
            if (_strategies.TryGetValue(this.Status, out ITaskStatusStrategy strategy))
            {
                strategy.ApplyStatus(this, row);
            }
            else
            {
                // Default color or no color if status is unknown
                row.BackColor = System.Drawing.Color.Transparent;
            }
        }
    }


}


