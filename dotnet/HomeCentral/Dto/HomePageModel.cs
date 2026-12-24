using Home_Central.Data.Entities;
using HomeCentral.Data.Entities;
using System.Security.Policy;

namespace HomeCentral.Dto;

public class HomePageModel
{
    public IEnumerable<HomeText> HomeTextTable = [];
    public IEnumerable<Linken> LinkTable = [];
}
