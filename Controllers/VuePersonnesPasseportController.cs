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


public class VuePersonnesPasseportController  : Controller 
{
	private readonly IVuePersonnesPasseportService _service;
	

	public VuePersonnesPasseportController(IVuePersonnesPasseportService service)
	{
	   _service = service;
	   
	}

	// POST: /VuePersonnesPasseport/ExportToCsv
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> ExportToCsvAsync(VuePersonnesPasseportDto dto, int page = 0, int pageSize = 10, string? sortOrder = null)
	{
	    var results = await _service.SearchAsync(dto, page, pageSize, sortOrder);


	    // 3. On aplatit les données dans une liste de dictionnaires
	    var exportData = (results.Content ?? new List<VuePersonnesPasseport>()).Select(item => new Dictionary<string, object>
	    {
{ "IdPersonne", item.IdPersonne },
{ "Nom", item.Nom },
{ "Prenom", item.Prenom },
{ "DateNaissance", item.DateNaissance },
{ "NumeroSs", item.NumeroSs },
{ "Isretired", item.Isretired },
{ "NumeroPasseport", item.NumeroPasseport },
{ "DateExpiration", item.DateExpiration },
	    }).ToList();

	    var csvContent = await _service.ExportToCsvAsync(exportData);
	    var bytes = Encoding.UTF8.GetBytes(csvContent);

	    Response.Headers["Content-Disposition"] = "attachment; filename=VuePersonnesPasseport.csv";

	    return File(bytes, "text/csv; charset=utf-8");
	}

	// GET: /VuePersonnesPasseport

	// GET: /VuePersonnesPasseport
	public async Task<IActionResult> Index(int page = 0, int pageSize = 10, string? sortOrder = null, string? sortBy = null)
	{
	    string finalSortOrder = !string.IsNullOrEmpty(sortBy)
	        ? WebUtils.AddSort(sortOrder, sortBy)
	        : sortOrder;

	    var results = await _service.GetAllAsync(page, pageSize, finalSortOrder);


	    var vm = new VuePersonnesPasseportViewModel
	    {
	        VuePersonnesPasseports = results.Content ?? new List<VuePersonnesPasseport>(),
	        Page = results.Page ?? new PageInfo { Number = page, Size = pageSize },
	        CurrentSort = finalSortOrder
	    };

	    return View(vm);
	}

	// POST: /VuePersonnesPasseport/Search
	[HttpPost]
	public async Task<IActionResult> Search(VuePersonnesPasseportDto dto, int page = 0, int pageSize = 10, string? sortOrder = null)
	{
	    var results = await _service.SearchAsync(dto, page, pageSize, sortOrder);


	    var vm = new VuePersonnesPasseportViewModel
	    {
	        VuePersonnesPasseports = results.Content ?? new List<VuePersonnesPasseport>(),
	        Page = results.Page ?? new PageInfo { Number = page, Size = pageSize },
	        SearchVuePersonnesPasseportCriteria = dto,
	        CurrentSort = sortOrder ?? string.Empty
	    };

	    return View("Index", vm);
	}

	// GET: /VuePersonnesPasseport/Details/idPersonne
	public async Task<IActionResult> Details(int idPersonne)
	{
	    var vuePersonnesPasseport = await _service.GetByIdAsync(idPersonne);
	    if (vuePersonnesPasseport == null) return NotFound();


	    var vm = new VuePersonnesPasseportViewModel
	    {
	        VuePersonnesPasseport = vuePersonnesPasseport,
	    };

	    return View(vm);
	}







}
