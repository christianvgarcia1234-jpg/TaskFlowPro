
using Microsoft.Maui.Storage;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;
using System;
using System.Threading.Tasks;
using TaskFlowPro.Models;

namespace TaskFlowPro.Services
{
    public class NotificationService
    {
        public async Task ScheduleTaskReminderAsync(
            StudentTask task)
        {
            // Remove any previous reminder for this task.
            LocalNotificationCenter.Current.Cancel(task.TaskID);

            bool remindersEnabled = Preferences.Default.Get(
                "RemindersEnabled", true);

            if (!remindersEnabled || task.IsCompleted)
                return;

            int reminderDays = Preferences.Default.Get(
                "ReminderDays", 1);

            // Schedule at 9 AM on the reminder date.
            DateTime reminderDate = task.DueDate.Date
                .AddDays(-reminderDays)
                .AddHours(9);

            if (reminderDate <= DateTime.Now)
                return;

            var notification = new NotificationRequest
            {
                NotificationId = task.TaskID,
                Title = "Assignment Reminder",
                Description =
                    $"{task.Title} is due " +
                    $"{task.DueDate:MMM dd, yyyy}.",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = reminderDate
                }
            };

            await LocalNotificationCenter.Current.Show(
                notification);
        }

        public void CancelTaskReminder(int taskId)
        {
            LocalNotificationCenter.Current.Cancel(taskId);
        }
    }
}
