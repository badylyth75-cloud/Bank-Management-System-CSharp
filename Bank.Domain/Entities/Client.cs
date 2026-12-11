

namespace Bank.Domain.Entities
{


	public class Client
	{
		public int ClientID { get; set; }

		public int PersonID { get; set; }

		public bool IsDeleted { get; set; }

		public DateTime CreatedAt { get; set; }

		public DateTime? DeletedAt { get; set; }



		public Person Person { get; set; } = null!;

		public Account? Account { get; set; }



    }

}
