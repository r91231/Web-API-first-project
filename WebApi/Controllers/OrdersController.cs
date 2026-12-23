using Microsoft.AspNetCore.Mvc;
using Services;
using Entities;
using DTOs;
using AutoMapper;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger,IMapper mapper)
        {
            _orderService = orderService;
            _logger = logger;
            _mapper = mapper;
        }
        // GET: api/<OrdersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOResponse>> Get(int id)
        {
            Order order = await _orderService.GetOrder(id);
            if(order==null)
                return NotFound();
            return Ok(_mapper.Map<OrderDTOResponse>(order));
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDTORequest)
        {
            Order order = _mapper.Map<Order>(orderDTORequest);
            try{
                Order? post = await _orderService.AddOrder(order);
                if (post == null)
                    return BadRequest();
                _logger.LogInformation($"--Added Order number {order.Id} by {order.UserId}--");
                OrderDTOResponse orderDTOResponse = _mapper.Map<OrderDTOResponse>(post);
                return CreatedAtAction(nameof(Get), new { id = order.Id }, orderDTOResponse);
            }
            catch (Exception ex)
            {
                return NotFound();
            }
            
        }
    }
}