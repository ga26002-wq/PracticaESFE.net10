using ESFE.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.DTOs;


public class UserResponse
{
    public int UserId { get; set; }

    public int RolId { get; set; }

    public string UserName { get; set; } = null!;

    public string UserNickname { get; set; } = null!;


    public bool UserStatus { get; set; }


    public string? RolName { get; set; }
}


public  class CreateUserRequest
{

    public int RolId { get; set; }

    public string UserName { get; set; } = null!;

    public string UserNickname { get; set; } = null!;

    public string UserPassword { get; set; } = null!;

    public bool UserStatus { get; set; }

    public DateTime RegistrationDate { get; set; }

}

public class UpdateUserRequest
{
    public int UserId { get; set; }

    public int RolId { get; set; }

    public string UserName { get; set; } = null!;

    public string UserNickname { get; set; } = null!;

    public string UserPassword { get; set; } = null!;

    public bool UserStatus { get; set; }

    public DateTime RegistrationDate { get; set; }

}


public  class RoleResponse
{
    public int RolId { get; set; }

    public string RolName { get; set; } = null!;

}

public class UserByIdResponse 
{
    public int UserId { get; set; }

    public int RolId { get; set; }

    public string UserName { get; set; } = null!;

    public string UserNickname { get; set; } = null!;

    public string UserPassword { get; set; } = null!;

    public bool UserStatus { get; set; }

    public DateTime RegistrationDate { get; set; }
}
