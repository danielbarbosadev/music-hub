using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using music_hub.Data;
using music_hub.Models;
using music_hub.ViewModels;

namespace music_hub.Controllers
{
    public class LoginController : Controller
    {
        private readonly MusicHubContext _contextDB;
        private readonly IPasswordHasher<Usuario> _senhaHaser;


        public LoginController(MusicHubContext contextDB, IPasswordHasher<Usuario> senhaHaser)
        {
            _contextDB = contextDB;
            _senhaHaser = senhaHaser;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel loginModel)
        {
            return View(loginModel);
        }
    }
}