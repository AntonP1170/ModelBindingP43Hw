
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ModelBindingHw.DTO;
using ModelBindingHw.Models;
using ModelBindingHw.Services;

namespace ModelBindingHw.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController:ControllerBase
{
    private readonly OrderService _orderService;
    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var  orders = await _orderService.GetOrders();
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrder([FromRoute]int id)
    {
        var order = await _orderService.GetOrder(id);
        if(order == null)
        {
            return NotFound("Order not found");
        }
        return Ok(order);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchOrders([FromQuery] string? number, [FromQuery] decimal? minTotal)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            return BadRequest("Параметр number є обов'язковим");
        }

        var orders = await _orderService.SearchOrders(number, minTotal);
        return Ok(orders);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutOrder([FromRoute] int id, [FromBody] OrderDTO order)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updatedOrder = await _orderService.UpdateOrder(id, order);
        if (updatedOrder == null)
        {
            return NotFound("Order not found");
        }

        return Ok(updatedOrder);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteOrder([FromRoute] int id)
    {
        var deleted = await _orderService.DeleteOrder(id);
        if (!deleted)
        {
            return NotFound("Order not found");
        }

        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> PostOrder([FromBody] OrderDTO order)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var createdOrder = await _orderService.CreateOrder(order);
        return Created($"/api/orders/{createdOrder.Id}",createdOrder);
    }

}