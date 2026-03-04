using Abc.Northwind.Business.Abstract;
using Abc.Northwind.MvcWeb.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abc.Northwind.MvcWeb.Controllers
{
    public class CartController : Controller
    {
        private ICartSessionService _cartSessionService;
        private ICartService _cartService;
        private IProductService _productService;

        public CartController(ICartSessionService cartSessionService, ICartService cartService, IProductService productService)
        {
            _cartSessionService = cartSessionService; _cartService = cartService; _productService = productService;
        }

       


        public ActionResult AddToCart(int productId)
        {
            var productToBeAdded = _productService.GetById(productId);
            var cart = _cartSessionService.GetCart();

            _cartService.AddToCart(cart,productToBeAdded);
            _cartSessionService.SetCart(cart);

            TempData.Add("message", string.Format("your product,{0},das succesfully added to the cart",productToBeAdded.ProductName)); ;

         return   RedirectToAction("Index-","Product");
        }
    }
}
