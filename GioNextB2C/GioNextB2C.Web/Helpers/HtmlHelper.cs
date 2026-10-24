using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Helpers
{
    public static class HtmlHelper
    {
        public static IHtmlContent GetPagination(this IHtmlHelper html, int currentPage, int totalPageCount, string previousLinkHref, string nextLinkHref, List<string> pageLinkHrefs)
        {
            string htmlString = string.Empty;
            string previousPageClass = currentPage != 1 ? "\"page-item\"" : "\"page-item disabled\"";

            htmlString = "<li class=" + previousPageClass + ">" +
                                "<a class=\"page-link\" href=" + previousLinkHref + " aria-label=\"Previous\">" +
                                                    "<span aria-hidden=\"true\">&laquo;</span>" +
                                                    "<span class=\"sr-only\">Previous</span>" +
                                "</a>" +
                          "</li>";

            foreach (var pageLinkHref in pageLinkHrefs)
            {
                htmlString += pageLinkHref;
            }

            string nextPageClass = currentPage != totalPageCount && totalPageCount != 0 ? "\"page-item\"" : "\"page-item disabled\"";

            htmlString += "<li class=" + nextPageClass + ">" +
                             "<a class=\"page-link\" href=" + nextLinkHref + " aria-label=\"Next\">" +
                                                 "<span aria-hidden=\"true\">&raquo;</span>" +
                                                 "<span class=\"sr-only\">Next</span>" +
                             "</a>" +
                       "</li>";

            return new HtmlString(htmlString);
        }

        public static Tuple<int, int> GetMinMaxPage(int currentPage, int totalPageCount)
        {
            int minPageNumber = 1;
            int maxPageNumber = totalPageCount;
            if (currentPage > 5)
            {
                minPageNumber = currentPage - 5;
            }
            if (currentPage + 5 < totalPageCount)
            {
                maxPageNumber = currentPage + 5;
            }

            if (maxPageNumber - minPageNumber < 10)
            {
                if (currentPage <= 5)
                {
                    maxPageNumber = maxPageNumber + (10 - (maxPageNumber - minPageNumber));
                }
                else
                {
                    minPageNumber = minPageNumber - (10 - (maxPageNumber - minPageNumber));
                }
            }

            return new Tuple<int, int>(minPageNumber, maxPageNumber);
        }
    }
}
