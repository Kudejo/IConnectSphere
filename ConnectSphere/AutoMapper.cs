namespace ConnectSphere
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // CreateMap<Source, Destination>();
            CreateMap<Product, GetProductDto>()
                .ForMember(dest => dest.Vendor_Name, opt => opt.MapFrom(src => src.Vendor.Name)); ;
            CreateMap<AddProductDto, Product>();
            CreateMap<CustomerCreateDto, Customer>();
            CreateMap<AddVendorDto, vendor>();
            CreateMap<UpdateProductDto, Product>()
                 .ForMember(d => d.Id, opt => opt.Ignore()) // never overwrite the key
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<CreatePostDto, Post>();
            CreateMap<Post, GetPostDto>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.user.Username))
                .ForMember(dest => dest.Category_Name, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments));
            CreateMap<Comment, GetCommentsDto>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username));
            CreateMap<AddCommentDto, Comment>();
            CreateMap<CreateCategoryDto, Category>();
                
        }
    }
}
