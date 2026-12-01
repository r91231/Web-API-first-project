using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Services;
using Entities;
using AutoMapper;
using DTOs;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _usersService;
        private IStrongPasswordService _passwordService;
        private IConfiguration _configuration;
        private readonly ILogger<UsersController> _logger;
        private readonly IMapper _mapper;
        public UsersController(IUserService usersService, IStrongPasswordService passwordService,IConfiguration configuration,ILogger<UsersController> logger,IMapper mapper)
        {
            _usersService = usersService;
            _passwordService = passwordService;
            _configuration = configuration;
            _logger = logger;
            _mapper = mapper;
        }


        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        //Why isn't it implemented? It should read the user with this id from the database and return it (or NotFound / NoContent)
        //The assignment asks all functions to use async/await: return Task<ActionResult<UserDTOResponse>> instead of string
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<UsersController>
        [HttpPost]
        //Why does the app say Email, FirstName and LastName are required? Check that the UserDTO receives the values from the request body
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserDTO userDTORequest)
        {
            User user = _mapper.Map<UserDTO, User>(userDTORequest);
            int score = int.Parse(_configuration["StrongPasswordScore:Developer"]);
            if (_passwordService.GetStrongPassword(user.Password).Score > (score!=null?score:4))
            {
                user = await _usersService.AddUser(user);
                _logger.LogInformation($"--Added User number {user.Id}, with email {user.Email}, with name {user.FirstName} {user.LastName}--");
                UserDTOResponse userDTO = _mapper.Map<User, UserDTOResponse>(user);
                return CreatedAtAction(nameof(Get), new { id = user.Id }, userDTO);
            }
            else
            {
                return BadRequest();
            }

        }

        [HttpPost("LogIn")]
        //Why does the app say Email is required on login? Check how the login DTO receives the email from the request body
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] LogInUserDTO logInDTO)
        {
            LogInUser logInUser = _mapper.Map<LogInUserDTO, LogInUser>(logInDTO);
            var user = await _usersService.GetUser(logInUser);
            if(user == null)
                return NoContent();
            _logger.LogInformation($"--Login attemped User, with email {logInUser.Email}--");
            UserDTOResponse userDTO = _mapper.Map<User, UserDTOResponse>(user);
            return Ok(userDTO);
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] UserDTO userDTORequest)
        {
            User updateUserDetails = _mapper.Map<UserDTO, User>(userDTORequest);
            if (_passwordService.GetStrongPassword(updateUserDetails.Password).Score >2)
            {
                await _usersService.UpdateUser(id, updateUserDetails);
                _logger.LogInformation($"--Update attemped User, with email {updateUserDetails.Email}, with name {updateUserDetails.FirstName} {updateUserDetails.LastName}--");
                return Ok();
            }
            else
            {
                return BadRequest();
            }
            
        }
    }
}
