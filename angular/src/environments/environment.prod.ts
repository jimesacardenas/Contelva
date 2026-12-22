import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

const oAuthConfig = {
  issuer: 'https://localhost:44393/',
  redirectUri: baseUrl,
  clientId: 'Contelva_App',
  responseType: 'code',
  scope: 'offline_access Contelva',
  requireHttps: 'remoteOnly',
};

export const environment = {
  production: true,
  // nginx answers with the public URLs, so one image works in every environment.
  remoteEnv: { url: '/getEnvConfig', mergeStrategy: 'deepmerge' },
  application: {
    baseUrl,
    name: 'Contelva',
  },
  oAuthConfig,
  apis: {
    default: {
      url: 'https://localhost:44393',
      rootNamespace: 'Contelva',
    },
    AbpAccountPublic: {
      url: oAuthConfig.issuer,
      rootNamespace: 'AbpAccountPublic',
    },
  },
} as Environment;
