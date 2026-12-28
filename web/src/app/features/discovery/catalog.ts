import { inject, Injectable } from '@angular/core';
import { ApiClient } from '../../core/api-client';

export interface Venue {
  id: string;
  address: string;
  description: string;
  totalCapacity: number;
  averageOccupancy: string;
  imageUrl: string | null;
  rating: number;
}

export interface Dish {
  id: string;
  name: string;
  description: string;
  dishType: string;
  price: number;
  weight: string;
  calories: string;
  proteins: string;
  fats: string;
  carbohydrates: string;
  vitamins: string;
  imageUrl: string | null;
  state: 'Available' | 'On stop' | 'Out of stock' | 'Unknown';
}

export type DishItem = Omit<Dish, 'fats'> & { Fats: string };

export interface ReviewPage {
  currentPage: number;
  totalPages: number;
  items: {
    username: string | null;
    comment: string | null;
    rating: number;
    createdAt: string;
  }[];
}

@Injectable({ providedIn: 'root' })
export class Catalog {
  private readonly api = inject(ApiClient);

  popular() {
    return this.api.get<DishItem[]>('/dishes/popular');
  }

  menu(category: string, sort: string) {
    const query = new URLSearchParams();
    if (category) query.set('dishType', category);
    query.set('sortBy', sort);
    return this.api.get<DishItem[]>('/dishes?' + query);
  }

  dish(id: string) {
    return this.api.get<Dish>('/dishes/' + encodeURIComponent(id));
  }

  locations() {
    return this.api.get<Venue[]>('/locations');
  }

  location(id: string) {
    return this.api.get<Venue>('/locations/' + encodeURIComponent(id));
  }

  specialties(id: string) {
    return this.api.get<DishItem[]>('/locations/' + encodeURIComponent(id) + '/dishes');
  }

  reviews(locationId: string, type: string, sort: string, page: number) {
    const query = new URLSearchParams({ locationId, type, sort, page: String(page) });
    return this.api.get<ReviewPage>('/feedback?' + query);
  }
}
