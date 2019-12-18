namespace LP.CMS.UI
{
    public class PossibleTime
    {
        public PossibleTime()
        {
        }

        public PossibleTime(int _weekDayId)
        {
            this.WeekDayID = _weekDayId;
        }

        public PossibleTime(int _weekDayId, int _lectureId, int _sectionId)
        {
            this.WeekDayID = _weekDayId;
            this.LectureID = _lectureId;
            this.SectionID = _sectionId;
        }

        public int WeekDayID { get; private set; }

        public int LectureID { get; private set; }

        public int SectionID { get; private set; }
    }
}