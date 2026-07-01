namespace StudentManagementAPI.DTOs
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int Tamil { get; set; }
        public int English { get; set; }
        public int Maths { get; set; }
        public int Science { get; set; }
        public int SocialScience { get; set; }
        public int Total { get; set; }
        public double Percentage { get; set; }
        public string Grade { get; set; } = string.Empty;
    }
}
