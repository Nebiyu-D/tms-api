
namespace TmsApi.Application.DTOs;

    public record StudentDetailDto(
        int Id, 
        string RegistrationNumber, 
        string Name, 
        int Age, 
        decimal GPA, 
        bool IsActive, 
        bool IsDeleted
    );


    
    //     public required string RegistrationNumber { get; set; }
    //     public required string Name { get; set; }
    //     public int Age { get; set; }
    //     public decimal GPA { get; set; }
    //     public bool IsActive {get; set;}
    //     public bool IsDeleted {get; set; }
    //     public int StudentCount {get; set;}
    // }

