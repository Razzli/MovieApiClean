using System.Text.Json.Serialization;

namespace Movie.Core.Paging
{
    public class PagingData<T>
    {
        public PagingData(PaginatedList<T> List)
        {
            PageIndex = List.PageIndex;
            PageSize = List.PageSize;
            TotalPages = List.TotalPages;
            TotalItems = List.Count;
        }
        [JsonPropertyName("Pageindex")]
        public int PageIndex { get; set; }
        [JsonPropertyName("Pagesize")]
        public int PageSize { get; set; }
        [JsonPropertyName("Totalpages")]
        public int TotalPages { get; set; }
        [JsonPropertyName("Totalitems")]
        public int TotalItems { get; set; }
        
    }
}
