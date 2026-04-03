// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
  modules: ['@nuxtjs/tailwindcss'],

  runtimeConfig: {
    public: {
      /** URL base del backend ASP.NET (sin barra final). */
      apiBase: process.env.NUXT_PUBLIC_API_BASE || 'http://localhost:5286',
    },
    currencyKey: process.env.CURRENCY_API_KEY,
  },

  app: {
    head: {
      title: 'JustEat',
      meta: [
        { name: 'description', content: 'JustEat — pedidos y restaurantes' },
      ],
      link: [
        {rel: 'stylesheet', href: 'https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined'},
      ]
    }
  },

  compatibilityDate: '2024-10-24',
})