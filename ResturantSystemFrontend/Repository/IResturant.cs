using ResturantSystemFrontend.Model;
using ResturantSystemFrontend.Models;

namespace ResturantSystemFrontend.Repository
{
    public interface IResturant
    {
        Task<bool> User(RegisterModel model);
        Task<LoginResponseDto> Login(Login model);
        Task<bool> CreateMenu(MenuItems model);
        Task<MenuItems> GetMenu(int id);
        Task<List<MenuItems>> MenuList();
        Task<bool> UpdateMenu(MenuItemsTDO model);
        Task<bool> Deletemenu(int id);

        Task<bool> Createtable(AddTables model);
        Task<List<AddTables>> List();
        Task<bool> EditTable(tableTDO model);
        Task<AddTables> Edittableid(int id);
        Task<bool> Deletetable(int id);
        Task<List<AddTables>> CheckAvailability();
        Task<List<Order>> Orderview();
        Task<bool> CompleteStatus(int id);
        Task<bool> CancelStatus(int id);

        Task<bool> AddOrderItems(OrderItems model);

    }
}

