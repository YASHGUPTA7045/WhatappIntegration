using Messaging.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WhatappDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
    private readonly ContactRepository _contactRepository;

    public ContactsController(ContactRepository contactRepository)
    {
        _contactRepository = contactRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllContacts()
    {
        var contacts = await _contactRepository.GetAllAsync();
        return Ok(contacts);
    }
}
