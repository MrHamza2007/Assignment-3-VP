using EducationalAnimationHub.Models;

namespace EducationalAnimationHub.Services
{
    public class AnimationService
    {
        private readonly List<AnimationItem> _animations;

        public string SelectedCategory { get; private set; } = "All";
        public bool ShowOnlyFavorites { get; private set; } = false;
        public AnimationItem? SelectedAnimation { get; private set; }
        public bool IsViewerVisible { get; private set; } = true;
        public bool IsExplanationExpanded { get; private set; } = true;

        public event Action? OnStateChanged;

        public AnimationService()
        {
            _animations = new List<AnimationItem>
            {
                new AnimationItem
                {
                    Id = 1,
                    Title = "Bubble Sort Algorithm",
                    Category = "Algorithms",
                    ShortSummary = "Step-by-step adjacent element comparison and swapping in O(n²) time.",
                    DetailedExplanation = "Bubble Sort repeatedly steps through an unsorted list, compares adjacent elements, and swaps them if they are in the wrong order. Larger values 'bubble' toward the end of the array after each full pass until no swaps are required.",
                    KeyTakeaways = "Time Complexity: O(n²) worst/average, O(n) best | Space Complexity: O(1) in-place.",
                    LocalFilePath = "animations/bubble-sort.gif",
                    SourceAttribution = "Custom Educational Asset (Inspired by LottieFiles Algorithms Collection)",
                    LicenseInfo = "CC0 1.0 Universal (Public Domain - Offline Educational Use)",
                    IsFavorite = true
                },
                new AnimationItem
                {
                    Id = 2,
                    Title = "Solar System Orbital Mechanics",
                    Category = "Astronomy",
                    ShortSummary = "Concentric planetary revolution around a central star under gravitational pull.",
                    DetailedExplanation = "In a heliocentric system, planets travel along elliptical orbits around the Sun. Inner planets experience stronger gravitational acceleration and complete their orbital periods significantly faster than outer planets, illustrating Kepler's Third Law.",
                    KeyTakeaways = "Inner orbits have higher angular velocity | Centripetal force is supplied by gravity.",
                    LocalFilePath = "animations/solar-system.gif",
                    SourceAttribution = "Custom Educational Asset (Inspired by LottieFiles Space & Astronomy)",
                    LicenseInfo = "CC0 1.0 Universal (Public Domain - Offline Educational Use)",
                    IsFavorite = false
                },
                new AnimationItem
                {
                    Id = 3,
                    Title = "2D Geometric Transformations",
                    Category = "Mathematics",
                    ShortSummary = "Simultaneous affine rotation and uniform scaling around the Cartesian origin.",
                    DetailedExplanation = "Linear transformations map coordinates in a 2D plane using transformation matrices. Rotating a polygon by angle θ and scaling by factor s modifies vertex coordinates via x' = s(x cos θ - y sin θ) and y' = s(x sin θ + y cos θ) while preserving shape proportions.",
                    KeyTakeaways = "Used heavily in computer graphics pipelines, CAD, and game engines.",
                    LocalFilePath = "animations/geometric-transform.gif",
                    SourceAttribution = "Custom Educational Asset (Inspired by LottieFiles Geometry Pack)",
                    LicenseInfo = "CC0 1.0 Universal (Public Domain - Offline Educational Use)",
                    IsFavorite = false
                },
                new AnimationItem
                {
                    Id = 4,
                    Title = "Meshing Spur Gear Mechanism",
                    Category = "Mechanical Engineering",
                    ShortSummary = "Rotational motion and torque transfer between a 12-tooth driver and 8-tooth driven gear.",
                    DetailedExplanation = "When two spur gears mesh, their teeth interlock to transmit rotational power without slippage. A larger driving gear (12 teeth) turning a smaller driven gear (8 teeth) increases angular speed by a 1.5x ratio while reversing rotational direction.",
                    KeyTakeaways = "Gear Ratio = Driven Teeth / Driver Teeth | Opposite rotational directions.",
                    LocalFilePath = "animations/gear-mechanism.gif",
                    SourceAttribution = "Custom Educational Asset (Inspired by LottieFiles Engineering & Mechanics)",
                    LicenseInfo = "CC0 1.0 Universal (Public Domain - Offline Educational Use)",
                    IsFavorite = true
                },
                new AnimationItem
                {
                    Id = 5,
                    Title = "Binary Search Tree In-Order Traversal",
                    Category = "Data Structures",
                    ShortSummary = "Recursive Left-Root-Right traversal producing keys in ascending sorted order.",
                    DetailedExplanation = "A Binary Search Tree (BST) maintains the invariant that all left descendants are smaller than the node and all right descendants are larger. Performing an In-Order traversal (Left → Node → Right) visits every element in strictly ascending order.",
                    KeyTakeaways = "Traversal Order: Left Subtree → Root → Right Subtree | Complexity: O(n).",
                    LocalFilePath = "animations/binary-tree.gif",
                    SourceAttribution = "Custom Educational Asset (Inspired by LottieFiles Computer Science)",
                    LicenseInfo = "CC0 1.0 Universal (Public Domain - Offline Educational Use)",
                    IsFavorite = false
                },
                new AnimationItem
                {
                    Id = 6,
                    Title = "Renewable Energy & Oxygen Cycle",
                    Category = "Environmental Science",
                    ShortSummary = "Clean wind energy generation paired with atmospheric oxygen replenishment.",
                    DetailedExplanation = "Transitioning from fossil fuels to wind turbines converts kinetic atmospheric energy directly into electricity with zero direct greenhouse emissions, supporting ecological balance and cleaner air quality.",
                    KeyTakeaways = "Zero direct CO₂ emissions | Sustainable kinetic-to-electrical energy conversion.",
                    LocalFilePath = "animations/carbon-cycle.gif",
                    SourceAttribution = "Custom Educational Asset (Inspired by LottieFiles Ecology & Environment)",
                    LicenseInfo = "CC0 1.0 Universal (Public Domain - Offline Educational Use)",
                    IsFavorite = false
                }
            };

            SelectedAnimation = _animations.First();
        }

        public List<string> GetCategories()
        {
            var categories = new List<string> { "All" };
            categories.AddRange(_animations.Select(a => a.Category).Distinct());
            return categories;
        }

        public List<AnimationItem> GetFilteredAnimations()
        {
            IEnumerable<AnimationItem> query = _animations;

            if (SelectedCategory != "All")
            {
                query = query.Where(a => a.Category.Equals(SelectedCategory, StringComparison.OrdinalIgnoreCase));
            }

            if (ShowOnlyFavorites)
            {
                query = query.Where(a => a.IsFavorite);
            }

            return query.ToList();
        }

        public int GetTotalCount() => _animations.Count;
        public int GetFavoritesCount() => _animations.Count(a => a.IsFavorite);

        public void SelectCategory(string category)
        {
            SelectedCategory = category;
            var filtered = GetFilteredAnimations();
            if (filtered.Any() && (SelectedAnimation == null || !filtered.Any(a => a.Id == SelectedAnimation.Id)))
            {
                SelectedAnimation = filtered.First();
            }
            NotifyStateChanged();
        }

        public void ToggleFavoritesFilter()
        {
            ShowOnlyFavorites = !ShowOnlyFavorites;
            var filtered = GetFilteredAnimations();
            if (filtered.Any() && (SelectedAnimation == null || !filtered.Any(a => a.Id == SelectedAnimation.Id)))
            {
                SelectedAnimation = filtered.First();
            }
            NotifyStateChanged();
        }

        public void SelectAnimation(AnimationItem animation)
        {
            SelectedAnimation = animation;
            IsViewerVisible = true;
            NotifyStateChanged();
        }

        public void SelectNextAnimation()
        {
            var filtered = GetFilteredAnimations();
            if (!filtered.Any()) return;

            if (SelectedAnimation == null)
            {
                SelectedAnimation = filtered.First();
            }
            else
            {
                int idx = filtered.FindIndex(a => a.Id == SelectedAnimation.Id);
                int nextIdx = (idx + 1) % filtered.Count;
                SelectedAnimation = filtered[nextIdx];
            }
            IsViewerVisible = true;
            NotifyStateChanged();
        }

        public void SelectPreviousAnimation()
        {
            var filtered = GetFilteredAnimations();
            if (!filtered.Any()) return;

            if (SelectedAnimation == null)
            {
                SelectedAnimation = filtered.First();
            }
            else
            {
                int idx = filtered.FindIndex(a => a.Id == SelectedAnimation.Id);
                int prevIdx = (idx - 1 + filtered.Count) % filtered.Count;
                SelectedAnimation = filtered[prevIdx];
            }
            IsViewerVisible = true;
            NotifyStateChanged();
        }

        public void ToggleFavorite(int animationId)
        {
            var item = _animations.FirstOrDefault(a => a.Id == animationId);
            if (item != null)
            {
                item.IsFavorite = !item.IsFavorite;
                NotifyStateChanged();
            }
        }

        public void ToggleViewerVisibility()
        {
            IsViewerVisible = !IsViewerVisible;
            NotifyStateChanged();
        }

        public void ToggleExplanationVisibility()
        {
            IsExplanationExpanded = !IsExplanationExpanded;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}
