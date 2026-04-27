using Microsoft.EntityFrameworkCore;

namespace StudentMVC.Common
{
    // 通用分页类（泛型类）
    public class PageList<T> : List<T>
    {
        public int PageIndex { get; set; }    // 当前页码
        public int PageSize { get; set; }     // 每页条数
        public int TotalCount { get; set; }   // 总条数
        public int TotalPages { get; set; }   // 总页数

        public bool HasPreviousPage => PageIndex > 1;          // 是否有上一页
        public bool HasNextPage => PageIndex < TotalPages;     // 是否有下一页

        // 构造函数：必须和类名完全一致（PageList<T>）
        public PageList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalCount = count;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            this.AddRange(items);
        }

        // 静态泛型方法：创建分页数据
        public static async Task<PageList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PageList<T>(items, count, pageIndex, pageSize);
        }
    }
}