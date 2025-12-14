using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WishlistApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : Controller
    {
        private static List<Wishlist> wishlists = new List<Wishlist>() ;
        
        // get: api/wishlist
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(wishlists);
        }

        // get: api/wishlist/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = wishlists.FirstOrDefault(w => w.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // post: api/wishlist/
        [HttpPost]
        public IActionResult Create(Wishlist wishlist)
        {
            wishlists.Add(wishlist);
            return Created();
        }

        // delete: api/wishlist/{id}
        [HttpDelete("{id}")]
        public IActionResult Remove(int id)
        {
            var item = wishlists.FirstOrDefault(w => w.Id == id);
            if (item == null) return NotFound();
            wishlists.RemoveAt(wishlists.FindIndex(w => w.Id == id));
            return Ok();
        }
    }
}
