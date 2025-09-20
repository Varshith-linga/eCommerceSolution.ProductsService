using AutoMapper;
using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services;
public class ProductService : IProductService
{
    private readonly IValidator<ProductAddRequest> _addValidator;
    private readonly IValidator<ProductUpdateRequest> _updateValidator;
    private readonly IMapper _mapper;

    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo, IMapper mapper, IValidator<ProductAddRequest> addValidator, IValidator<ProductUpdateRequest> updateValidator)
    {
        _repo = repo;
        _mapper = mapper;
        _addValidator = addValidator;
        _updateValidator = updateValidator;
    }
    public async Task<ProductResponse?> AddProduct(ProductAddRequest request)
    {
        if (request == null) throw new ArgumentNullException(nameof(request));
        ValidationResult validationResult = await _addValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            string errors= string.Join(", ",validationResult.Errors.Select(err => err.ErrorMessage));
            throw new ArgumentException(errors);
        }
        Product product=_mapper.Map<Product>(request);
        Product? addedProduct=await _repo.AddProduct(product);
        if(addedProduct == null)
        {
            return null;
        }
        ProductResponse productResponse= _mapper.Map<ProductResponse>(addedProduct);
        return productResponse;
    }

    public async Task<bool> DeleteProduct(Guid productId)
    {
        Product? product = await _repo.GetProductByCondition(temp => temp.ProductID == productId);
        if(product == null)
        {
            return false;
        }
       bool deleted=await _repo.DeleteProduct(productId);
        return deleted;
    }

    public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        Product? product = await _repo.GetProductByCondition(conditionExpression);
        if(product == null)
        {
            return null;
        }

        ProductResponse productResponse=_mapper.Map<ProductResponse>(product);  
        return productResponse;
    }

    public async Task<List<ProductResponse>> GetProducts()
    {
        IEnumerable<Product?> products = await _repo.GetProducts();
        IEnumerable<ProductResponse> productResponse = _mapper.Map<IEnumerable<ProductResponse>>(products);
        return productResponse.ToList();
    }

    public async Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        IEnumerable<Product?> products = await _repo.GetProductsByCondition(conditionExpression);
        IEnumerable<ProductResponse?> productResponse = _mapper.Map<IEnumerable<ProductResponse>>(products);
        return productResponse.ToList();
    }

    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest request)
    {
        Product? existedProduct = await _repo.GetProductByCondition(temp => temp.ProductID == request.ProductID);
        if (existedProduct == null)
        {
            throw new ArgumentException("Invalid Product ID");
        }
        ValidationResult validationResult = await _updateValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            string errors = string.Join(", ", validationResult.Errors.Select(err => err.ErrorMessage));
            throw new ArgumentException(errors);
        }
        Product? product=_mapper.Map<Product>(request);
        Product? updatedProduct = _ = await _repo.UpdateProduct(product);
        ProductResponse? productResponse=_mapper.Map<ProductResponse>(updatedProduct);
        return productResponse;
    }
}
