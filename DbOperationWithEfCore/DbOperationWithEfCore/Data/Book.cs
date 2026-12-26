namespace DbOperationWithEfCore.Data
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string  Description { get; set; }
        public int NoofPages { get; set; }
        public bool isActive { get; set; }

        public DateTime DateTime { get; set; }


        public int LanguageId { get; set; }

        public Language Language { get; set; }


    }
}
