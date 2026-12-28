import { Component, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { CatalogPhoto } from '../../shared/catalog-photo';
import { ReadState, ReadStatus } from '../../shared/read-state';
import { Catalog, DishItem } from './catalog';
import { DishList } from './dish-list';

@Component({
  imports: [CatalogPhoto, DishList, ReadStatus],
  templateUrl: './menu.html',
  styleUrls: ['./discovery.scss', './menu.scss'],
})
export class Menu {
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly catalog = inject(Catalog);
  protected readonly dishes = new ReadState<DishItem[]>();
  protected readonly categories = [
    { value: '', label: 'All dishes' },
    { value: 'Appetizer', label: 'Appetizers' },
    { value: 'MainCourse', label: 'Main Courses' },
    { value: 'Dessert', label: 'Desserts' },
  ];
  protected readonly sorts = [
    { value: 'PopularityDescending', label: 'Most popular' },
    { value: 'PopularityAscending', label: 'Least popular' },
    { value: 'PriceAscending', label: 'Price: Low to high' },
    { value: 'PriceDescending', label: 'Price: High to low' },
  ];
  protected category = '';
  protected sort = this.sorts[0].value;

  constructor() {
    this.route.queryParamMap.pipe(takeUntilDestroyed()).subscribe((params) => {
      this.category = this.categories.find((x) => x.value === params.get('category'))?.value ?? '';
      this.sort =
        this.sorts.find((x) => x.value === params.get('sort'))?.value ?? this.sorts[0].value;
      this.dishes.load(this.catalog.menu(this.category, this.sort));
    });
  }

  protected filter(category: string, sort: string) {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { category: category || null, sort },
      queryParamsHandling: 'merge',
    });
  }
}
