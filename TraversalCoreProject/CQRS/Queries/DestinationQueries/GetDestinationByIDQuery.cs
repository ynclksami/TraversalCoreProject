namespace TraversalCoreProject.CQRS.Queries.DestinationQueries
{
    public class GetDestinationByIDQuery
    {
        public GetDestinationByIDQuery(int id)  //constructor yapıldı.
        {
            this.id = id;
        }

        public int id { get; set; }
    }
}
