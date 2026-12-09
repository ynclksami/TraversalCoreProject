namespace TraversalCoreProject.CQRS.Results.DestinationResults
{
    public class GetDestinationByIDQueryResult
    {
        //Verilerin detayını getirmek için id kullanılacak.
        public int DestinationID { get; set; }
        public string City { get; set; }
        public string DayNight { get; set; }
        public double Price { get; set; }
    }
}
