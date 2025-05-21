global using System.Diagnostics;
global using System.Reflection;
global using System.Security.Claims;
global using System.Text.Json.Serialization;

global using Carter;

global using FluentValidation;

global using Kvno.ProtokollApp.BL;
global using Kvno.ProtokollApp.BL.Contracts;
global using Kvno.ProtokollApp.DL.Database;
global using Kvno.ProtokollApp.Security;
global using Kvno.ProtokollApp.Server.Middlewares;
global using Kvno.ProtokollApp.Shared;
global using Kvno.ProtokollApp.Shared.Auth;
global using Kvno.ProtokollApp.Shared.Defaults;
global using Kvno.ProtokollApp.Shared.Models;

global using Microsoft.AspNetCore.Authentication;
global using Microsoft.AspNetCore.Authentication.Cookies;
global using Microsoft.AspNetCore.Authentication.OpenIdConnect;
global using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
global using Microsoft.AspNetCore.DataProtection;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.RazorPages;
global using Microsoft.EntityFrameworkCore;

global using Serilog;
global using Serilog.Core;
global using Serilog.Events;
