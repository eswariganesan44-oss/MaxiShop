using MaxiShop.Application.DTO.Category;
using MaxiShop.Domain.Model;
using MaxiShop.Application.Service;
using MaxiShop.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

using MaxiShop.Application.Service.Categories;


namespace MaxiShop.Application.Service.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto createCategoryDto)
        {
          var category = _mapper.Map<Category> (createCategoryDto);
            var createdCategory = await _categoryRepository.CreateAsync(category);
            return _mapper.Map<CategoryDto>(createdCategory);
        }

        public async Task DeleteAsync(int id)
        { 
            var category = _categoryRepository.GetByIdAsync(x => x.Id == id);
            if (category == null)
                throw new Exception($"There is no category with id {id}");
            await _categoryRepository.DeleteAsync(await category);
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(x => x.Id == id);
            if (category == null)
            
                return null;
            return _mapper.Map<CategoryDto>(category);
            
        }

        public async Task UpdateAsync(UpdateCategoryDto updateCategoryDto)
        {
            var category = await _categoryRepository.GetByIdAsync(x=> x.Id == updateCategoryDto.Id);
            if (category == null)
            
                throw new Exception($"There is no category with id {updateCategoryDto.Id}");
            _mapper.Map(updateCategoryDto, category);
            await _categoryRepository.UpdateAsync(category);
        }
    }
}
