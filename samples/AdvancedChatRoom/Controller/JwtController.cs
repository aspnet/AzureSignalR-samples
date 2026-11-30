// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Azure.SignalR.Samples.AdvancedChatRoom
{
    [Route("jwt")]
    public class JwtController : Controller
    {
        private static readonly SecurityKey SigningKey = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));

        private static readonly JwtSecurityTokenHandler JwtTokenHandler = new JwtSecurityTokenHandler();

        public static readonly SigningCredentials SigningCreds = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256);

        public const string Issuer = "ChatJwt";

        public const string Audience = "ChatJwt";

        [HttpGet("login")]
        public IActionResult Login([FromQuery] string username, [FromQuery] string role)
        {
            return IssueToken(username, role, includeExpiration: false);
        }

        [HttpGet("token")]
        public IActionResult Token([FromQuery] string username, [FromQuery] string role)
        {
            return IssueToken(username, role, includeExpiration: true);
        }

        private IActionResult IssueToken(string username, string role, bool includeExpiration)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(role))
            {
                return BadRequest("Username and role is required.");
            }

            if (!IsExistingUser(username))
            {
                return Unauthorized();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, username),
                new Claim(ClaimTypes.Role, role)
            };

            var claimsIdentity = new ClaimsIdentity(claims);

            var token = JwtTokenHandler.CreateJwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                subject: claimsIdentity,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: SigningCreds
            );
            
            var accessToken = JwtTokenHandler.WriteToken(token);
            if (includeExpiration)
            {
                return Ok(new
                {
                    accessToken,
                    expiresAt = new DateTimeOffset(token.ValidTo, TimeSpan.Zero)
                });
            }

            return Ok(accessToken);
        }

        private bool IsExistingUser(string username)
        {
            return username.StartsWith("jwt");
        }
    }
}
