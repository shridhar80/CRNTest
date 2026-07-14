using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IItemService
    {
        Task<IEnumerable<ItemDto>> GetAllItemsAsync(int pageNumber = 1, int pageSize = 10);

        Task<ItemDto?> GetItemByIdAsync(int id);

        Task<ItemDto> CreateItemAsync(CreateItemDto dto);

        Task<bool> UpdateItemAsync(int id, UpdateItemDto dto);

        Task<bool> DeleteItemAsync(int id);
    }
}
