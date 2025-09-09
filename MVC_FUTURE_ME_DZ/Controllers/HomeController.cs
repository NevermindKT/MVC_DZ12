using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_FUTURE_ME_DZ.Data;
using MVC_FUTURE_ME_DZ.Models;
using MVC_FUTURE_ME_DZ.ViewModels;
using System;
using System.Diagnostics;

namespace MVC_FUTURE_ME_DZ.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public HomeController(AppDbContext context)
        {
            _appDbContext = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(MessageViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var message = new Message
            {
                To = model.To,
                Subject = model.Subject,
                Body = model.Body,
                ScheduledTime = model.ScheduledTime,
                IsSent = false
            };

            _appDbContext.Messages.Add(message);
            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Create");
        }

        public async Task<IActionResult> Index()
        {
            var mails = await _appDbContext.Messages.ToListAsync();
            return View(mails);
        }
    }
}
