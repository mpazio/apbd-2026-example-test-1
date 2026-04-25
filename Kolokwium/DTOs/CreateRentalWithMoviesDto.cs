namespace Kolokwium.DTOs;

public class CreateRentalWithMoviesDto
{
    public DateTime RentalDate { get; set; }
    public List<CreateMovieDetailsDto> Movies { get; set; } = [];
}