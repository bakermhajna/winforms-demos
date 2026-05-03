using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using Syncfusion.Schedule;
using Syncfusion.Windows.Forms.Schedule;

namespace SchedulerControlDll
{
    /// <summary>
    /// A UserControl wrapping Syncfusion's ScheduleControl for use in Magic XPA.
    /// Subscribe to <see cref="NewAppointmentAdded"/> to be notified when the user
    /// saves a new appointment through the built-in appointment dialog.
    /// </summary>
    public class SchedulerUserControl : UserControl
    {
        private ScheduleControl scheduleControl;
        private EventingDataProvider dataProvider;

        /// <summary>
        /// Fired after a new appointment is committed to the data provider.
        /// </summary>
        public event EventHandler<AppointmentAddedEventArgs> NewAppointmentAdded;

        /// <summary>
        /// Provides direct access to the underlying ScheduleControl if needed.
        /// </summary>
        public ScheduleControl ScheduleControl => scheduleControl;

        public SchedulerUserControl()
        {
            scheduleControl = new ScheduleControl();
            scheduleControl.Dock = DockStyle.Fill;
            scheduleControl.ScheduleType = ScheduleViewType.Month;
            scheduleControl.Appearance.VisualStyle = Syncfusion.Windows.Forms.GridVisualStyles.Metro;

            dataProvider = new EventingDataProvider();
            dataProvider.MasterList = new SchedulerAppointmentList();
            dataProvider.AppointmentAdded += OnProviderAppointmentAdded;

            scheduleControl.DataSource = dataProvider;

            Controls.Add(scheduleControl);
        }

        private void OnProviderAppointmentAdded(object sender, AppointmentAddedEventArgs e)
        {
            NewAppointmentAdded?.Invoke(this, e);
        }

        // -----------------------------------------------------------------------
        // Inner data provider — intercepts AddItem to fire NewAppointmentAdded
        // -----------------------------------------------------------------------
        private class EventingDataProvider : SchedulerDataProvider
        {
            public event EventHandler<AppointmentAddedEventArgs> AppointmentAdded;

            public override void AddItem(IScheduleAppointment item)
            {
                base.AddItem(item);
                AppointmentAdded?.Invoke(this, new AppointmentAddedEventArgs(item));
            }
        }
    }

    // ---------------------------------------------------------------------------
    // Minimal data provider — stores appointments in memory
    // ---------------------------------------------------------------------------
    public class SchedulerDataProvider : ScheduleDataProvider
    {
        private SchedulerAppointmentList masterList;

        public SchedulerAppointmentList MasterList
        {
            get { return masterList; }
            set { masterList = value; }
        }

        public override IScheduleAppointmentList GetSchedule(DateTime startDate, DateTime endDate)
        {
            ScheduleAppointmentList list = new ScheduleAppointmentList();
            DateTime start = startDate.Date;
            DateTime end = endDate.Date;
            foreach (ScheduleAppointment item in masterList)
            {
                if ((item.StartTime.Date >= start && item.StartTime.Date <= end)
                    || (item.EndTime.AddMinutes(-1).Date > start && item.EndTime.Date <= end))
                {
                    list.Add(item);
                }
            }
            list.SortStartTime();
            return list;
        }

        public override IScheduleAppointmentList GetScheduleForDay(DateTime day)
        {
            ScheduleAppointmentList list = new ScheduleAppointmentList();
            day = day.Date;
            foreach (ScheduleAppointment item in masterList)
            {
                if (item.StartTime.Date == day || (item.EndTime.Date == day && item.EndTime > day))
                    list.Add(item);
            }
            return list;
        }

        public override void CommitChanges()
        {
            IsDirty = false;
        }

        public override IScheduleAppointment NewScheduleAppointment()
        {
            return new ScheduleAppointment();
        }

        public override void AddItem(IScheduleAppointment item)
        {
            masterList.Add(item);
        }

        public override void RemoveItem(IScheduleAppointment item)
        {
            masterList.Remove(item);
        }
    }

    // ---------------------------------------------------------------------------
    // Appointment list
    // ---------------------------------------------------------------------------
    [Serializable]
    public class SchedulerAppointmentList : ScheduleAppointmentList, ISerializable
    {
        public SchedulerAppointmentList() : base() { }

        protected SchedulerAppointmentList(SerializationInfo info, StreamingContext context)
        {
            List = (ArrayList)info.GetValue("List", typeof(ArrayList));
        }

        void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("List", List);
        }

        public override IScheduleAppointment NewScheduleAppointment()
        {
            return new ScheduleAppointment();
        }
    }
}
