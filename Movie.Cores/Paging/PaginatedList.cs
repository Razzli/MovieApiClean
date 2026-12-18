namespace Movie.Core.Paging
{
    public class PaginatedList<T> : List<T>
    {
        private int _pageSize;
        private readonly int _maxPageSize = 100;
        private int _pageIndex;
        private int _totalPages;

        public PaginatedList(IEnumerable<T> collection) : base(collection)
        {
            CreatePaginatedList(collection, _maxPageSize, 1);
        }
        public PaginatedList(IEnumerable<T> collection, int pageSize) : base(collection)
        {
            CreatePaginatedList(collection, pageSize, 1);
        }
        public PaginatedList(IEnumerable<T> collection, int pageSize, int pageIndex) : base(collection)
        {
            CreatePaginatedList(collection, pageSize, pageIndex);
        }

        public static async Task<PaginatedList<T>> CreatePaginatedListAsync(IEnumerable<T> collection)
        {
            return new PaginatedList<T>(collection);
        }
        public static async Task<PaginatedList<T>> CreatePaginatedListAsync(IEnumerable<T> collection, int pageSize)
        {
            return new PaginatedList<T>(collection, pageSize);
        }
        public static async Task<PaginatedList<T>> CreatePaginatedListAsync(IEnumerable<T> collection, int pageSize, int pageIndex)
        {
            return new PaginatedList<T>(collection, pageSize, pageIndex);
        }

        private void CreatePaginatedList(IEnumerable<T> collection, int pageSize, int pageIndex)
        {
            if (collection == null)
            {
                throw new ArgumentNullException("Collection cannot be null");
            }

            if (pageSize > _maxPageSize || pageSize <= 0) PageSize = _maxPageSize;
            else PageSize = pageSize;

            TotalPages = (collection.Count() / PageSize) + 1;
            if (pageIndex <= 0 || pageIndex > _totalPages) PageIndex = 1;
            else PageIndex = pageIndex;
        }

        public bool HasNextPage => _pageIndex < _totalPages;
        public List<T> GetCurrentPage()
        {
            if (this.HasNextPage) return new List<T>(this.GetRange((PageIndex-1) * PageSize, PageSize));
            return new List<T>(this.GetRange((PageIndex-1) * PageSize, this.Count-((PageIndex-1)*PageSize)));
        }
            

        public int PageSize { get => _pageSize; set => _pageSize = value; }
        public int PageIndex { get => _pageIndex; set => _pageIndex = value; }
        public int TotalPages { get => _totalPages; set => _totalPages = value; }
    }
}
