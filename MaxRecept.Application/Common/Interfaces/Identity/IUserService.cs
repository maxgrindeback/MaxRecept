// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace MaxRecept.Application.Common.Interfaces.Identity;

public interface IUserService
{
	List<ApplicationUserDto> DataSource { get; }
	event Func<Task>? OnChange;
	void Initialize();
	void Refresh();
}