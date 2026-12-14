using MovieHub.Core.Models.MovieViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Models.Pagination
{
    public class Pager
    {
        public Pager() { }

        public Pager(int totalItems, int page, int pageSize = 10)
        {
            int totalPages = (int)Math.Ceiling((decimal)totalItems / pageSize);
            int currentPage = page;

            int startPage = currentPage - 2 <= 0 ? 1 : currentPage - 2;
            int endPage = currentPage + 2 > totalPages ? totalPages : currentPage + 2;

            if (endPage > 5) { startPage = Math.Max(1, endPage - 4); }

            this.TotalItems = totalItems;
            this.CurrentPage = currentPage;
            this.PageSize = pageSize;
            this.TotalPages = totalPages;
            this.StartPage = startPage;
            this.EndPage = endPage;
        }

        public int TotalItems { get; private set; }
        public int CurrentPage { get; private set; }
        public int PageSize { get; private set; }
        public int TotalPages { get; private set; }
        public int StartPage { get; private set; }
        public int EndPage { get; private set; }

        public string? Controller { get; set; }
        public string? Action { get; set; }

        public IBaseFilter? Filter { get; set; }
    }
}
