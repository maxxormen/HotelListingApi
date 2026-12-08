using System.Collections.Generic;

namespace HotelListingApiCommon.Models.Paging;

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public PaginationMetadata Metadata { get; set; } = new PaginationMetadata();
}
