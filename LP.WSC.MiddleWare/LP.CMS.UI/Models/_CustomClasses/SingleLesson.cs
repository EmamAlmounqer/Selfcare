namespace LP.CMS.UI
{
    public class SingleLesson
    {
        public SingleLesson()
        {
        }

        public SingleLesson(int _teacherId,int _gradeId, int _sectionId, int _lessonId, int _materialId)
        {
            this.TeacherId = _teacherId;
            this.SectionId = _sectionId;
            this.LessonId = _lessonId;
            this.MaterialId = _materialId;
            this.GradeId = _gradeId;
            this.AssingedCount = 0;
        }

        public int TeacherId { get; set; }

        public int LessonId { get; set; }

        public int GradeId { get; set; }
        public int SectionId { get; set; }

        public int MaterialId { get; set; }

        public int TargetLectureIndex { get; set; }

        public int AssingedCount { get; set; }
        public PossibleTime PossibleTime { get; set; }
    }
}