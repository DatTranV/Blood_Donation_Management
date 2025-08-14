using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BloodDonationSystem.Repositories.DatTV.Models;
using BloodDonationSystem.Services.DatTV;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace BloodDonationSystem.MVCWebApp.DatTV.Controllers
{
    public class BloodSeekersDatTvsController : Controller
    {
        private readonly IServiceProviders _serviceProviders;

        public BloodSeekersDatTvsController(IServiceProviders serviceProviders)
        {
            _serviceProviders = serviceProviders;
        }

        //// GET: BloodSeekersDatTvs
        //public async Task<IActionResult> Index()
        //{
        //    var bloodSeeker = await _serviceProviders.BloodSeekersDatTvService.GetAllAsync();
        //    return View(bloodSeeker);
        //}

        // GET: BloodSeekersDatTvs/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var userlocations = await _serviceProviders.UserLocationsDatTvService.GetByBloodSeekerId(id.Value);
            var bloodSeekersDatTv = await _serviceProviders.BloodSeekersDatTvService.GetByIdAsync(id.Value);
            if (bloodSeekersDatTv == null)
            {
                return NotFound();
            }

            return View(bloodSeekersDatTv);
        }

        [Authorize]
        //GET: BloodSeekersDatTvs/Create
        public async Task<IActionResult> CreateAsync()
        {
            var userAccount = await _serviceProviders.SystemUserAccountService.GetAll();
            var bloodGroup = await _serviceProviders.BloodGroupHienNhService.GetAllAsync();

            ViewData["BloodGroupHienNhid"] = new SelectList(bloodGroup, "BloodGroupHienNhid", "BloodGroupName");
            ViewData["UserAccountId"] = new SelectList(userAccount, "UserAccountId", "Email");
            return View();
        }

        // POST: BloodSeekersDatTvs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "1,2")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( BloodSeekersDatTv bloodSeekersDatTv)
        {
            var bloodSeeker = await _serviceProviders.BloodSeekersDatTvService.GetAllAsync();
            //var userAccount = await _serviceProviders.SystemUserAccountService.GetAllAsync();
            var bloodGroup = await _serviceProviders.BloodGroupHienNhService.GetAllAsync();

            if (ModelState.IsValid)
            {
                await _serviceProviders.BloodSeekersDatTvService.CreateAsync(bloodSeekersDatTv);
                return RedirectToAction(nameof(Index));
            }
            //ViewData["BloodGroupHienNhid"] = new SelectList(bloodGroup, "BloodGroupHienNhid", "BloodGroupHienNhid", bloodSeekersDatTv.BloodGroupHienNhid);
            //ViewData["UserAccountId"] = new SelectList(bloodSeeker, "UserAccountId", "UserAccountId", bloodSeekersDatTv.UserAccountId);
            return View(bloodSeekersDatTv);
        }

        //// GET: BloodSeekersDatTvs/Edit/5
        [Authorize]
        ///
        public async Task<IActionResult> Edit(int? id)
        {
            var userAccount = await _serviceProviders.SystemUserAccountService.GetAll();
            var bloodGroup = await _serviceProviders.BloodGroupHienNhService.GetAllAsync();
            if (id == null)
            {
                return NotFound();
            }

            var bloodSeekersDatTv = await _serviceProviders.BloodSeekersDatTvService.GetByIdAsync(id.Value);
            if (bloodSeekersDatTv == null)
            {
                return NotFound();
            }
            ViewData["BloodGroupHienNhid"] = new SelectList(bloodGroup, "BloodGroupHienNhid", "BloodGroupName");
            ViewData["UserAccountId"] = new SelectList(userAccount, "UserAccountId", "Email");
            return View(bloodSeekersDatTv);
        }

        // POST: BloodSeekersDatTvs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "1,2")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Bind("BloodSeekersDatTvid,UserAccountId,BloodGroupHienNhid,Gender,Notes,Status,DesiredSearchRadius,DateOfBirth,IsSeeker,RequestedDate,QuantityNeeded")]
        public async Task<IActionResult> Edit(int id, BloodSeekersDatTv bloodSeekersDatTv)
        {
            if (id != bloodSeekersDatTv.BloodSeekersDatTvid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _serviceProviders.BloodSeekersDatTvService.UpdateAsync(bloodSeekersDatTv);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (id != bloodSeekersDatTv.BloodSeekersDatTvid)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            //ViewData["BloodGroupHienNhid"] = new SelectList(_context.BloodGroupHienNhs, "BloodGroupHienNhid", "BloodGroupHienNhid", bloodSeekersDatTv.BloodGroupHienNhid);
            //ViewData["UserAccountId"] = new SelectList(_context.SystemUserAccounts, "UserAccountId", "Email", bloodSeekersDatTv.UserAccountId);
            return View(bloodSeekersDatTv);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLocation(UserLocationsDatTv userLocations)
        {

            if (ModelState.IsValid)
            {
                await _serviceProviders.UserLocationsDatTvService.CreateAsync(userLocations);
                return RedirectToAction(nameof(Index));
            }
            return View(userLocations);
        }

        [Authorize]

        // GET: BloodSeekersDatTvs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodSeekersDatTv = await _serviceProviders.BloodSeekersDatTvService.GetByIdAsync(id.Value);
            if (bloodSeekersDatTv == null)
            {
                return NotFound();
            }

            return View(bloodSeekersDatTv);
        }

        // POST: BloodSeekersDatTvs/Delete/5
        [Authorize(Roles = "1")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
       
                await _serviceProviders.BloodSeekersDatTvService.DeleteAsync(id);
            
            return RedirectToAction(nameof(Index));
        }

        //get: BloodSeekersDatTvs/Search
        [Authorize]

        public async Task<IActionResult> Index(
         string? name,
         string? address,
         string? locationType,
         int? bloodGroupId,
         int pageNumber = 1,
         int pageSize = 5)
        {
            var resultTuple = await _serviceProviders.BloodSeekersDatTvService
                .SearchWithCountAsync(name, address, locationType, bloodGroupId, pageNumber, pageSize);

            var results = resultTuple.Results;
            var totalCount = resultTuple.TotalCount;

        
            ViewBag.TotalCount = totalCount;
            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = pageSize;

          
            ViewBag.Name = name;
            ViewBag.Address = address;
            ViewBag.LocationType = locationType;
            ViewBag.BloodGroupId = bloodGroupId;

            ViewBag.BloodGroups = await _serviceProviders.BloodGroupHienNhService.GetAllAsync();
            ViewBag.LocationTypes = await _serviceProviders.UserLocationsDatTvService.GetAllAsync();

            return View(results);
        }




        //private bool BloodSeekersDatTvExists(int id)
        //{
        //    return _context.BloodSeekersDatTvs.(e => e.BloodSeekersDatTvid == id);
        //}
    }
}
