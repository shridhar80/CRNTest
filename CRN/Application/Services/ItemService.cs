using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ItemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ItemDto>> GetAllItemsAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var items = await _unitOfWork.Items.GetAllAsync(pageNumber, pageSize);

                return _mapper.Map<IEnumerable<ItemDto>>(items);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving items.", ex);
            }
        }

        public async Task<ItemDto?> GetItemByIdAsync(int id)
        {
            try
            {
                var item = await _unitOfWork.Items.GetByIdAsync(id);

                if (item == null)
                    return null;

                return _mapper.Map<ItemDto>(item);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving item with Id {id}.", ex);
            }
        }

        public async Task<ItemDto> CreateItemAsync(CreateItemDto createItemDto)
        {
            try
            {
                // Check whether Product exists
                var product = await _unitOfWork.Products.GetByIdAsync(createItemDto.ProductId);

                if (product == null)
                    throw new Exception($"Product with Id {createItemDto.ProductId} does not exist.");

                var item = _mapper.Map<Item>(createItemDto);

                await _unitOfWork.Items.AddAsync(item);
                await _unitOfWork.SaveChangesAsync();

                return _mapper.Map<ItemDto>(item);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the item.", ex);
            }
        }

        public async Task<bool> UpdateItemAsync(int id, UpdateItemDto updateItemDto)
        {
            try
            {
                var item = await _unitOfWork.Items.GetByIdAsync(id);

                if (item == null)
                    return false;

                // Check whether Product exists
                var product = await _unitOfWork.Products.GetByIdAsync(updateItemDto.ProductId);

                if (product == null)
                    throw new Exception($"Product with Id {updateItemDto.ProductId} does not exist.");

                item.ProductId = updateItemDto.ProductId;
                item.Quantity = updateItemDto.Quantity;

                _unitOfWork.Items.UpdateAsync(item);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while updating item with Id {id}.", ex);
            }
        }

        public async Task<bool> DeleteItemAsync(int id)
        {
            try
            {
                var item = await _unitOfWork.Items.GetByIdAsync(id);

                if (item == null)
                    return false;

                _unitOfWork.Items.DeleteAsync(item);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while deleting item with Id {id}.", ex);
            }
        }
    }
}
