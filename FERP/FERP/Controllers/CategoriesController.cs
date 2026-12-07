using FERP.Core.DTOs.Input;
using FERP.Core.Interfaces;
using FERP.Data.Common.Messages;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FERP.Controllers
{
    public class CategoriesController : BaseController
    {
        private readonly ICategoryService _categoryService;
        private readonly ICurrentFamilyService _currentFamilyService;

        public CategoriesController(
            ICategoryService categoryService,
            ICurrentFamilyService currentFamilyService)
        {
            _categoryService = categoryService;
            _currentFamilyService = currentFamilyService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();

            if (familyId == null)
            {
                return RedirectToAction("Index", "Families");
            }

            var categories = await _categoryService.GetFamilyCategoriesAsync(
                GetUserId(),
                familyId.Value);

            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();

            if (familyId == null)
            {
                return RedirectToAction("Index", "Families");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto inputModel)
        {
            if (!ModelState.IsValid)
            {
                return View(inputModel);
            }

            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();

            if (familyId == null)
            {
                return RedirectToAction("Index", "Families");
            }

            try
            {
                await _categoryService.CreateCategoryAsync(
                    GetUserId(),
                    familyId.Value,
                    inputModel);

                TempData["SuccessMessage"] = SuccessMessages.CategoryCreated;

                return RedirectToAction(nameof(Index));
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError(nameof(inputModel.Name), ex.Message);
                return View(inputModel);
            }
        }
    }
}