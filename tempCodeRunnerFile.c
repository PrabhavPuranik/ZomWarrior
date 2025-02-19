#include <stdio.h>

int main()
{
    float a[50], t;
    int i, j, n;

    printf("Enter the number: ");
    scanf("%d", &n);

    printf("Enter the elements:\n");

    for (i = 0; i < n; i++)
        scanf("%f", &a[i]);

    printf("Before sorting :\n");

    for (i = 0; i < n; i++)
        printf("%f\t\n", a[i]);

    
    for (i = 0; i < n - 1; i++)
    {
        for (j = i + 1; j < n; j++)
        {
            if (a[i] > a[j])
            {
                t = a[i];
                a[i] = a[j];
                a[j] = t;
            }
        }
    }

    printf("After sorting :\n");
    for (i = 0; i < n; i++)
        printf("%f\t\n", a[i]);

    return 0; // indicating successful execution
}
