using System;
using System.Collections.Generic;
using System.Text;

namespace AsyncJsonApplication
{
    public record TodoItem
        (
    int? UserId = null,
    int? Id = null,
    string? Title = null,
    bool? Completed = null
);
}
