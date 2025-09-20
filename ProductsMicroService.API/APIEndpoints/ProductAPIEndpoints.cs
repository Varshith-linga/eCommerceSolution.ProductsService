using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Validators;
using FluentValidation;
using FluentValidation.Results;

namespace ProductsMicroService.API.APIEndpoints;
public static class ProductAPIEndpoints
{
    public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
    {
        //GET /api/products
        app.MapGet("/api/products", async (IProductService productService) =>
        {
            List<ProductResponse> productResponses= await productService.GetProducts();
            return Results.Ok(productResponses);
        }).WithName("GetAllProducts")
.WithTags("Products").WithOpenApi();
        //GET /api/products/search/product-id/0000-000-00-00-0000
        app.MapGet("/api/products/search/product-id/{ProductID:guid}", async (IProductService productService,Guid ProductID) =>
        {
            ProductResponse? productResponses = await productService.GetProductByCondition(temp=>temp.ProductID==ProductID);
            return Results.Ok(productResponses);
        }).WithName("SearchProduct")
.WithTags("Products").WithOpenApi();
        //GET //api/products/search/XXXXXXXXXXXXXXXXXXX
        app.MapGet("/api/products/search/{SearchString}", async (IProductService productService,string SearchString) =>
        {
            IEnumerable<ProductResponse?> productsByProductName = await productService.GetProductsByCondition(temp=> temp.ProductName!=null && temp.ProductName.Contains(SearchString,StringComparison.OrdinalIgnoreCase));
            IEnumerable<ProductResponse?> productsBYCategory = await productService.GetProductsByCondition(temp => temp.Category != null && temp.Category.Contains(SearchString, StringComparison.OrdinalIgnoreCase));
            var products = productsByProductName.Union(productsBYCategory);
            return Results.Ok(products);
        }).WithName("SearchProducts")
.WithTags("Products").WithOpenApi();
        //DELETE //api/products/0000-000-00-00-0000
        app.MapDelete("/api/products/{ProductID:guid}", async (IProductService productService, Guid ProductID) =>
        {
            ProductResponse? productResponses = await productService.GetProductByCondition(temp => temp.ProductID == ProductID);
            bool isDeleted=await productService.DeleteProduct(ProductID);
            if (isDeleted)
            {
                return Results.Ok(true);
            }
            else
            {
                return Results.Problem("Error in adding Product");
            }
        }).WithName("DeleteProduct")
.WithTags("Products").WithOpenApi();
        //PUT //api/products
        app.MapPut("/api/products", async (IProductService productService, IValidator<ProductUpdateRequest> productUpdateRequestValidator, ProductUpdateRequest updateProduct) =>
        {
            ValidationResult validationResult = await productUpdateRequestValidator.ValidateAsync(updateProduct);
            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors = validationResult.Errors
                .GroupBy(temp => temp.PropertyName)
                .ToDictionary(grp => grp.Key, grp => grp
                .Select(err => err.ErrorMessage).ToArray());
                return Results.ValidationProblem(errors);
            }
            var productResponse = await productService.UpdateProduct(updateProduct);
            if (productResponse != null)
                return Results.Created($"/api/products/search/product-id/{productResponse.ProductID}", productResponse);
            else
                return Results.Problem("Error in adding Product");
        }).WithName("UpdateProduct")
.WithTags("Products").WithOpenApi();
        //POST //api/products
        app.MapPost("/api/products", async (IProductService productService,IValidator<ProductAddRequest> productAddRequestValidator, ProductAddRequest addProduct) =>
        {
            ValidationResult validationResult= await productAddRequestValidator.ValidateAsync(addProduct);
            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors = validationResult.Errors
                .GroupBy(temp => temp.PropertyName)
                .ToDictionary(grp=>grp.Key,grp=>grp
                .Select(err=>err.ErrorMessage).ToArray());
                return Results.ValidationProblem(errors);
            }
            var productResponse = await productService.AddProduct(addProduct);
            if(productResponse != null) 
                return Results.Created($"/api/products/search/product-id/{productResponse.ProductID}",productResponse);
            else
                return Results.Problem("Error in adding Product");
        }).WithName("AddProduct")
.WithTags("Products").WithOpenApi();
        return app;
    }
}

