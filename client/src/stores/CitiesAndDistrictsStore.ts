import { defineStore } from 'pinia'
import axios from 'axios'

export interface District {
  id: number
  name: string
}

export class City {
  id: number = 0
  name: string = ''
  districts: Array<District> = []

  constructor(p?: Partial<City> | null) {
    if (p) Object.assign(this, p)
  }
}

let loadingPromise: Promise<void> | null = null

const useCitiesAndDistrictsStore = defineStore('citiesAndDistrictsStore', {
  state: () => ({
    values: new Array<City>(),
    isLoaded: false
  }),
  actions: {
    async ensureLoaded() {
      if (this.isLoaded) return
      if (!loadingPromise) {
        loadingPromise = this.loadCitiesAndDistricts().finally(() => {
          loadingPromise = null
        })
      }
      await loadingPromise
    },
    async loadCitiesAndDistricts() {
      const response = await axios.get<City[]>('/CitiesAndDistricts.json', { baseURL: '' })
      if (response.isSuccess && Array.isArray(response.data)) {
        this.values = response.data.map((element) => new City(element))
        this.isLoaded = true
      }
    },
    getCity(id: number): City | undefined {
      return this.values.find((x) => x.id === id)
    },
    getDistrict(cityId: number, districtId: number): District | undefined {
      return this.getCity(cityId)?.districts.find((x) => x.id === districtId)
    }
  }
})

export { useCitiesAndDistrictsStore }
