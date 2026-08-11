namespace GenesisDb.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models;
using Models.Dto;
using Services.Interface;
using GenesisDb.Utils;
using GenesisDb.Filters;
using GenesisDb.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text;
using System.IO;


public class CategorieController  : Controller 
{
	private readonly ICategorieService _service;
	

	public CategorieController(ICategorieService service)
	{
	   _service = service;
	   
	}

	// POST: /Categorie/ExportToCsv
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> ExportToCsvAsync(CategorieDto dto, int page = 0, int pageSize = 10, string? sortOrder = null)
	{
	    var results = await _service.SearchAsync(dto, page, pageSize, sortOrder);


	    // 3. On aplatit les données dans une liste de dictionnaires
	    var exportData = (results.Content ?? new List<Categorie>()).Select(item => new Dictionary<string, object>
	    {
{ "Id", item.Id },
{ "NomCategorie", item.NomCategorie },
{ "Description", item.Description },
	    }).ToList();

	    var csvContent = await _service.ExportToCsvAsync(exportData);
	    var bytes = Encoding.UTF8.GetBytes(csvContent);

	    Response.Headers["Content-Disposition"] = "attachment; filename=Categorie.csv";

	    return File(bytes, "text/csv; charset=utf-8");
	}

	// GET: /Categorie

	// GET: /Categorie
	public async Task<IActionResult> Index(int page = 0, int pageSize = 10, string? sortOrder = null, string? sortBy = null)
	{
	    string finalSortOrder = !string.IsNullOrEmpty(sortBy)
	        ? WebUtils.AddSort(sortOrder, sortBy)
	        : sortOrder;

	    var results = await _service.GetAllAsync(page, pageSize, finalSortOrder);


	    var vm = new CategorieViewModel
	    {
	        Categories = results.Content ?? new List<Categorie>(),
	        Page = results.Page ?? new PageInfo { Number = page, Size = pageSize },
	        CurrentSort = finalSortOrder
	    };

	    return View(vm);
	}

	// POST: /Categorie/Search
	[HttpPost]
	public async Task<IActionResult> Search(CategorieDto dto, int page = 0, int pageSize = 10, string? sortOrder = null)
	{
	    var results = await _service.SearchAsync(dto, page, pageSize, sortOrder);


	    var vm = new CategorieViewModel
	    {
	        Categories = results.Content ?? new List<Categorie>(),
	        Page = results.Page ?? new PageInfo { Number = page, Size = pageSize },
	        SearchCategorieCriteria = dto,
	        CurrentSort = sortOrder ?? string.Empty
	    };

	    return View("Index", vm);
	}

	// GET: /Categorie/Details/id
	public async Task<IActionResult> Details(int id)
	{
	    var categorie = await _service.GetByIdAsync(id);
	    if (categorie == null) return NotFound();


	    var vm = new CategorieViewModel
	    {
	        Categorie = categorie,
	    };

	    return View(vm);
	}

	// GET: /Categorie/Create
	public async Task<IActionResult> Create()
	{
	    var vm = await BuildFormViewModel(new Categorie());
	    return View(vm);
	}

	// POST: /Categorie/Create
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CategorieViewModel vm)
	{
	    if (ModelState.IsValid)
	    {
	        try
	        {
	            await _service.AddAsync(vm.Categorie);
	            return RedirectToAction(nameof(Index));
	        }
	        catch (Exception ex)
	        {
	            string detailedMessage = GlobalExceptionFilter.GetInnermostMessage(ex);
	            ModelState.AddModelError("", detailedMessage);
	        }
	    }

	    var reloadedVm = await BuildFormViewModel(vm.Categorie);
	    return View(reloadedVm);
	}

	// GET: /Categorie/Edit/id
	public async Task<IActionResult> Edit(int id)
	{
	    var categorie = await _service.GetByIdAsync(id);
	    if (categorie == null) return NotFound();

	    var vm = await BuildFormViewModel(categorie);
	    return View(vm);
	}

	// POST: /Categorie/Edit/id
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(CategorieViewModel vm)
	{
	    if (ModelState.IsValid)
	    {
	        try
	        {
	            await _service.UpdateAsync(vm.Categorie);
	            return RedirectToAction(nameof(Index));
	        }
	        catch (Exception ex)
	        {
	            string detailedMessage = GlobalExceptionFilter.GetInnermostMessage(ex);
	            ModelState.AddModelError("", detailedMessage);
	        }
	    }

	    var reloadedVm = await BuildFormViewModel(vm.Categorie);
	    return View(reloadedVm);
	}

	// POST: /Categorie/Delete/id
	[HttpPost, ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(int id)
	{
	    await _service.DeleteAsync(id);
	    return RedirectToAction(nameof(Index));
	}

	private async Task<CategorieViewModel> BuildFormViewModel(Categorie categorie)
	{
	    return new CategorieViewModel
	    {
	        Categorie = categorie,
	    };
	}

}
