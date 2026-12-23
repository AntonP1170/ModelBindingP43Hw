using Microsoft.AspNetCore.Mvc;
using ModelBindingHw.Models;
using ModelBindingHw.Services;

namespace ModelBindingHw.Controllers;

/// <summary>Manages orders</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;
    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>Return list of orders</summary>
    /// <response code="200">Orders returned</response>
    [HttpGet]
    [ProducesResponseType<IEnumerable<Order>>(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetOrders()
    {
        var orders = await _orderService.GetOrders();
        return Ok(orders);
    }

    /// <summary>Return order by id</summary>
    /// <remarks>Id generated ORM</remarks>
    /// <param name="id" example="1">Order id</param>
    /// <response code="200">Order returned</response>
    /// <response code="404">Order not found</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<Order>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await _orderService.GetOrder(id);
        if (order == null)
        {
            return NotFound();
        }
        return Ok(order);
    }

    /// <summary>Create order</summary>
    /// <remarks>Order data sent by client</remarks>
    /// <param name="orderDto">Order data sent by client</param>
    /// <response code="201">Order created</response>
    /// <response code="400">Invalid order data</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<Order>(StatusCodes.Status201Created)]
    public async Task<ActionResult<Order>> CreateOrder([FromBody] OrderDto orderDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("Invalid data");
        }

        var order = new Order
        {
            Number = orderDto.Number,
            Total = orderDto.Total,
            CreatedAt = orderDto.CreatedAt
        };
        await _orderService.CreateOrder(order);
        return Created($"/api/orders/{order.Id}", order);
    }

    /// <summary>Update order</summary>
    /// <remarks>Id generated ORM</remarks>
    /// <param name="id" example="1">Order id</param>
    /// <param name="orderDto">Order data sent by client</param>
    /// <response code="200">Order updated</response>
    /// <response code="400">Invalid order data</response>
    /// <response code="404">Order not found</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<Order>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOrder(int id, [FromBody] OrderDto orderDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("Invalid data");
        }

        var order = new Order
        {
            Id = id,
            Number = orderDto.Number,
            Total = orderDto.Total,
            CreatedAt = orderDto.CreatedAt
        };
        var updatedOrder = await _orderService.UpdateOrder(order);
        if (updatedOrder == null)
        {
            return NotFound();
        }
        return Ok(updatedOrder);
    }

    /// <summary>Delete order</summary>
    /// <remarks>Id generated ORM</remarks>
    /// <param name="id" example="1">Order id</param>
    /// <response code="204">Order deleted</response>
    /// <response code="404">Order not found</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var deletedOrder = await _orderService.DeleteOrder(id);
        if (deletedOrder == null)
        {
            return NotFound();
        }
        return NoContent();
    }
}
