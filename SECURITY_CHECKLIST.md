# APNA SATHI Security Checklist

- [ ] Set a strong production JWT key through secret manager
- [ ] Set a production SQL Server connection through secret manager
- [ ] Restrict CORS to production HTTPS origins
- [ ] Enable HTTPS certificates and HSTS
- [ ] Configure refresh-cookie Secure/SameSite settings
- [ ] Rotate refresh tokens on every refresh
- [ ] Add server-side authorization to every private endpoint
- [ ] Validate register/login/mobile/password input
- [ ] Validate all file MIME types and maximum sizes
- [ ] Store uploads outside webroot
- [ ] Never cache private API responses or tokens in PWA cache
- [ ] Add audit logs for sensitive actions
- [ ] Configure logging without passwords or token values
- [ ] Use parameterized EF Core queries
- [ ] Add alerting and per-IP rate limits
- [ ] Perform dependency and vulnerability scans
- [ ] Verify official government and mandi sources with last-verified dates
