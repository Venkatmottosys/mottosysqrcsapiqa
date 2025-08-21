using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    /// <summary>
    /// Request model for managing label generation request items
    /// </summary>
    public class LabelGenerationRequestItemBO
    {
        /// <summary>
        /// The ID of the label generation request
        /// </summary>
        [Required]
        public int GenerationRequestId { get; set; }

        /// <summary>
        /// List of line item IDs to be associated with the generation request
        /// </summary>
        [Required]
        public List<int> RequestedLineItemIds { get; set; } = new List<int>();
    }
}
