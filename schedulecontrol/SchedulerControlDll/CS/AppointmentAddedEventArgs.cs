using System;
using Syncfusion.Schedule;

namespace SchedulerControlDll
{
    public class AppointmentAddedEventArgs : EventArgs
    {
        public string Subject { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public string Location { get; private set; }
        public bool AllDay { get; private set; }
        public string Content { get; private set; }

        public AppointmentAddedEventArgs(IScheduleAppointment appointment)
        {
            Subject = appointment.Subject;
            StartTime = appointment.StartTime;
            EndTime = appointment.EndTime;
            Location = appointment.LocationValue;
            AllDay = appointment.AllDay;
            Content = appointment.Content;
        }
    }
}
