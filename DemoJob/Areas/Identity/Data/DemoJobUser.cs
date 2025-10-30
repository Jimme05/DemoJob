using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace DemoJob.Areas.Identity.Data;

// Add profile data for application users by adding properties to the DemoJobUser class
public class DemoJobUser : IdentityUser
{
    public string? FirstName { get; set; }   
    public string? LastName { get; set; }

    // Allow nulls in the CLR model to match nullable database column(s)
    public byte[]? ProfilePictur { get; set; }
}

