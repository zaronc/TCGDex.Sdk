using System;
using System.Collections.Generic;
using System.Linq;
using TCGDex.Sdk.Statics;

namespace TCGDex.Sdk
{
    public class QueryOperations
    {
        private Dictionary<string, string> _filters = new Dictionary<string, string>();
        private string _sortField;
        private string _sortOrder;
        private int? _page;
        private int? _itemsPerPage;

        public QueryOperations Filter(string field, string value, FilterType type = FilterType.Like)
        {
            string prefix;
            switch (type)
            {
                case FilterType.Like:
                    prefix = "";
                    break;
                case FilterType.NotLike:
                    prefix = "not:";
                    break;
                case FilterType.Eq:
                    prefix = "eq:";
                    break;
                case FilterType.Neq:
                    prefix = "neq:";
                    break;
                case FilterType.Gte:
                    prefix = "gte:";
                    break;
                case FilterType.Lte:
                    prefix = "lte:";
                    break;
                case FilterType.Gt:
                    prefix = "gt:";
                    break;
                case FilterType.Lt:
                    prefix = "lt:";
                    break;
                case FilterType.Null:
                    prefix = "null:";
                    break;
                case FilterType.NotNull:
                    prefix = "notnull:";
                    break;
                default:
                    prefix = "";
                    break;
            }

            _filters[field] = $"{prefix}{value}";
            return this;
        }

        public QueryOperations SortBy(string field, SortOrder order = SortOrder.Asc)
        {
            _sortField = field;
            _sortOrder = order == SortOrder.Asc ? "ASC" : "DESC";
            return this;
        }

        public QueryOperations Paginate(int page, int itemsPerPage = 100)
        {
            _page = page;
            _itemsPerPage = itemsPerPage;
            return this;
        }

        public string BuildQueryString()
        {
            var queryParams = new List<string>();

            foreach (var filter in _filters)
            {
                queryParams.Add($"{filter.Key}={Uri.EscapeDataString(filter.Value)}");
            }

            if (!string.IsNullOrEmpty(_sortField))
            {
                queryParams.Add($"sort:field={_sortField}");
                if (!string.IsNullOrEmpty(_sortOrder))
                {
                    queryParams.Add($"sort:order={_sortOrder}");
                }
            }

            if (_page.HasValue)
            {
                queryParams.Add($"pagination:page={_page.Value}");
                if (_itemsPerPage.HasValue)
                {
                    queryParams.Add($"pagination:itemsPerPage={_itemsPerPage.Value}");
                }
            }

            return queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
        }
    }
}