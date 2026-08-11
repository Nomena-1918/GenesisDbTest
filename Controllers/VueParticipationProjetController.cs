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


public class VueParticipationProjetController  : Controller 
{
	private readonly IVueParticipationProjetService _service;
	

	public VueParticipationProjetController(IVueParticipationProjetService service)
	{
	   _service = service;
	   
	}

	// POST: /VueParticipationProjet/ExportToCsv
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> ExportToCsvAsync(VueParticipationProjetDto dto, int page = 0, int pageSize = 10, string? sortOrder = null)
	{
	    var results = await _service.SearchAsync(dto, page, pageSize, sortOrder);


	    // 3. On aplatit les données dans une liste de dictionnaires
	    var exportData = (results.Content ?? new List<VueParticipationProjet>()).Select(item => new Dictionary<string, object>
	    {
{ "IdPersonne", item.IdPersonne },
{ "Nom", item.Nom },
{ "Prenom", item.Prenom },
{ "IdProjet", item.IdProjet },
{ "NomProjet", item.NomProjet },
{ "DateDebut", item.DateDebut },
{ "BudgetEstime", item.BudgetEstime },
{ "RoleDansProjet", item.RoleDansProjet },
{ "DateInscription", item.DateInscription },
	    }).ToList();

	    var csvContent = await _service.ExportToCsvAsync(exportData);
	    var bytes = Encoding.UTF8.GetBytes(csvContent);

	    Response.Headers["Content-Disposition"] = "attachment; filename=VueParticipationProjet.csv";

	    return File(bytes, "text/csv; charset=utf-8");
	}

	// GET: /VueParticipationProjet

	// GET: /VueParticipationProjet
	public async Task<IActionResult> Index(int page = 0, int pageSize = 10, string? sortOrder = null, string? sortBy = null)
	{
	    string finalSortOrder = !string.IsNullOrEmpty(sortBy)
	        ? WebUtils.AddSort(sortOrder, sortBy)
	        : sortOrder;

	    var results = await _service.GetAllAsync(page, pageSize, finalSortOrder);


	    var vm = new VueParticipationProjetViewModel
	    {
	        VueParticipationProjets = results.Content ?? new List<VueParticipationProjet>(),
	        Page = results.Page ?? new PageInfo { Number = page, Size = pageSize },
	        CurrentSort = finalSortOrder
	    };

	    return View(vm);
	}

	// POST: /VueParticipationProjet/Search
	[HttpPost]
	public async Task<IActionResult> Search(VueParticipationProjetDto dto, int page = 0, int pageSize = 10, string? sortOrder = null)
	{
	    var results = await _service.SearchAsync(dto, page, pageSize, sortOrder);


	    var vm = new VueParticipationProjetViewModel
	    {
	        VueParticipationProjets = results.Content ?? new List<VueParticipationProjet>(),
	        Page = results.Page ?? new PageInfo { Number = page, Size = pageSize },
	        SearchVueParticipationProjetCriteria = dto,
	        CurrentSort = sortOrder ?? string.Empty
	    };

	    return View("Index", vm);
	}

	// GET: /VueParticipationProjet/Details/idPersonne
	public async Task<IActionResult> Details(int idPersonne)
	{
	    var vueParticipationProjet = await _service.GetByIdAsync(idPersonne);
	    if (vueParticipationProjet == null) return NotFound();


	    var vm = new VueParticipationProjetViewModel
	    {
	        VueParticipationProjet = vueParticipationProjet,
	    };

	    return View(vm);
	}







}
