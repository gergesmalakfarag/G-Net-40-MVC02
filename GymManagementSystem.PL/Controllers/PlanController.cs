//using G_Net_34_MVC01.DbContexts;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace G_Net_34_MVC01.Controllers
//{
//    public class PlanController : Controller
//    {
//        public async Task<IActionResult> Index()
//        {
//            var Plan = await _context.Plan.ToListAsync();
//            return View(Plan);
//        }

//        public async Task<IActionResult> Drtails(int id)
//        {
//            var plan = await _context.Plan.FirstOrDefaultAsync(x => x.Id == id);
//            if (plan == null)
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            return View(plan);

        
//        }
//    }
//}
