using MaxRecept.Application.Common;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Models;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class CommentService(ICommentRepository commentRepository) : ICommentService
{
    private readonly ICommentRepository _commentRepository = commentRepository;
    

}