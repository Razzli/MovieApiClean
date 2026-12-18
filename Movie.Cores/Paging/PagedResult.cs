using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.Paging
{
    public class PagedResult <T>
    {
        public PagedResult(PaginatedList<T> List)
        {
            Data = List.GetCurrentPage();
            Meta = new PagingData<T>(List);
        }

        public List<T> Data { get; set; } = [];
        public PagingData<T> Meta { get; set; }
    }
}
